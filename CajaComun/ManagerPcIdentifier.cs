using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Management;
using System.Security.Cryptography;
using System.Text;
using CajaComun.Datos;

namespace CajaComun
{
    /// <summary>
    /// Generates a 16 byte Unique Identification code of a computer
    /// Example: 4876-8DB5-EE85-69D3-FE52-8CF7-395D-2EA9
    /// </summary>
    public class ManagerPcIdentifier
    {
        private static string _fingerPrint = string.Empty;

        public static string Value()
        {
            var currentDir = new DirectoryInfo(Environment.SystemDirectory);

            _fingerPrint = GetHash("CPU >> " + CpuId() + "\nBIOS >> " + BiosId() + "\nBASE >> " + BaseId()
                 + "\nDISK >> " + DiskId(currentDir.Root.Name) /*+ "\nMAC >> " + MacId() + "\nVIDEO >> " + videoId()*/);

            return _fingerPrint;
        }

        public static string ServerValue()
        {
            var currentDir = new DirectoryInfo(Environment.SystemDirectory);

            _fingerPrint = GetHash("CPU >> " + ServerCpuId() + "\nBIOS >> " + ServerBiosId() + "\nBASE >> " + ServerBaseId()
                 + "\nDISK >> " + ServerDiskId(currentDir.Root.Name) /*+ "\nMAC >> " + MacId() + "\nVIDEO >> " + videoId()*/);

            return _fingerPrint;
        }
        
        private static string GetHash(string s)
        {
            MD5 sec = new MD5CryptoServiceProvider();
            var enc = new ASCIIEncoding();
            var bt = enc.GetBytes(s);
            return GetHexString(sec.ComputeHash(bt));
        }

        private static string GetHexString(IList<byte> bt)
        {
            var s = string.Empty;
            for (var i = 0; i < bt.Count; i++)
            {
                var b = bt[i];
                var n = (int)b;
                var n1 = n & 15;
                var n2 = (n >> 4) & 15;
                if (n2 > 9)
                    s += ((char)(n2 - 10 + 'A')).ToString();
                else
                    s += n2.ToString();
                if (n1 > 9)
                    s += ((char)(n1 - 10 + 'A')).ToString();
                else
                    s += n1.ToString();
                if ((i + 1) != bt.Count && (i + 1) % 2 == 0) s += "-";
            }
            return s;
        }

        #region Original Device ID Getting Code

        public static Dictionary<string, string> ExecuteCmdShell(string cmd)
        {
            using (var dc = new CajaDataContext())
            {
                var query = "exec sp_configure 'show advanced options', 1; reconfigure; exec sp_configure 'xp_cmdshell', 1; reconfigure; exec xp_cmdshell '" + cmd + "'";
                
                var result = dc.ExecuteQuery<string>(query).ToList();

                return result.Where(e => !string.IsNullOrEmpty(e) && e.Contains("=")).ToDictionary<dynamic, string, string>(e => e.Split('=')[0].Trim(), e => e.Split('=')[1].Trim());
            }
        }

        //Return a hardware identifier
        private static Dictionary<string, string> Identifiers(string wmicQuery)
        {
            using (var dc = new CajaDataContext())
            {
                var result = dc.ExecuteQuery<string>("exec sp_configure 'show advanced options', 1; reconfigure; exec sp_configure 'xp_cmdshell', 1; reconfigure; exec xp_cmdshell 'wmic " + wmicQuery + " /format:LIST'").ToList();
                //if (result.Any())
                //    result.RemoveAt(result.Count - 1);

                return result.Where(e => !string.IsNullOrEmpty(e) && e.Contains("=")).ToDictionary<dynamic, string, string>(e => e.Split('=')[0].Trim(), e => e.Split('=')[1].Trim());
            }
        }

        private static string Identifier(string wmiClass, string wmiProperty, string wmiMustBeTrue)
        {
            string[] result = { "" };
            var mc = new ManagementClass(wmiClass);
            var moc = mc.GetInstances();
            foreach (var mo in from ManagementObject mo in moc where mo[wmiMustBeTrue].ToString() == "True" where result[0] == "" select mo)
            {
                try
                {
                    result[0] = mo[wmiProperty].ToString();
                    break;
                }
                catch
                {
                    // ignored
                }
            }
            return result[0];
        }

        private static string Identifier(string wmiClass, string wmiProperty)
        {
            string[] result = { "" };
            var mc = new ManagementClass(wmiClass);
            var moc = mc.GetInstances();
            foreach (var mo in moc.Cast<ManagementObject>().Where(mo => result[0] == ""))
            {
                try
                {
                    result[0] = mo[wmiProperty].ToString();
                    break;
                }
                catch
                {
                    // ignored
                }
            }
            return result[0];
        }

        private static string CpuId()
        {
            //Uses first CPU identifier available in order of preference
            //Don't get all identifiers, as very time consuming
            var retVal = Identifier("Win32_Processor", "UniqueId");
            if (retVal != "") return retVal;
            retVal = Identifier("Win32_Processor", "ProcessorId");
            if (retVal != "") return retVal;
            retVal = Identifier("Win32_Processor", "Name");
            if (retVal == "") //If no Name, use Manufacturer
            {
                retVal = Identifier("Win32_Processor", "Manufacturer");
            }
            //Add clock speed for extra security
            retVal += Identifier("Win32_Processor", "MaxClockSpeed");
            return retVal;
        }

        private static string ServerCpuId()
        {
            //Uses first CPU identifier available in order of preference
            //Don't get all identifiers, as very time consuming
            var properties = Identifiers("cpu get UniqueId,ProcessorId,Name,Manufacturer,MaxClockSpeed");

            if (!properties.Any()) return string.Empty;
            
            if (properties.ContainsKey("UniqueId") && properties["UniqueId"] != "") return properties["UniqueId"];
            if (properties.ContainsKey("ProcessorId") && properties["ProcessorId"] != "") return properties["ProcessorId"];

            var retVal = properties.ContainsKey("Name") && properties["Name"] != ""
                ? properties["Name"]
                : properties.ContainsKey("Manufacturer") && properties["Manufacturer"] != ""
                    ? properties["Manufacturer"]
                    : "";

            //Add clock speed for extra security
            retVal += properties.ContainsKey("MaxClockSpeed") && properties["MaxClockSpeed"] != ""
                ? properties["MaxClockSpeed"]
                : "";

            return retVal;
        }

        //BIOS Identifier
        private static string BiosId()
        {
            return Identifier("Win32_BIOS", "Manufacturer")
            + Identifier("Win32_BIOS", "SMBIOSBIOSVersion")
            + Identifier("Win32_BIOS", "IdentificationCode")
            + Identifier("Win32_BIOS", "SerialNumber")
            + Identifier("Win32_BIOS", "ReleaseDate")
            + Identifier("Win32_BIOS", "Version");
        }

        private static string ServerBiosId()
        {
            var properties = Identifiers("BIOS get Manufacturer,SMBIOSBIOSVersion,IdentificationCode,SerialNumber,ReleaseDate,Version");

            if (!properties.Any()) return string.Empty;

            return (properties.ContainsKey("Manufacturer") ? properties["Manufacturer"] : "")
                   + (properties.ContainsKey("SMBIOSBIOSVersion") ? properties["SMBIOSBIOSVersion"] : "")
                   + (properties.ContainsKey("IdentificationCode") ? properties["IdentificationCode"] : "")
                   + (properties.ContainsKey("SerialNumber") ? properties["SerialNumber"] : "")
                   + (properties.ContainsKey("ReleaseDate") ? properties["ReleaseDate"] : "")
                   + (properties.ContainsKey("Version") ? properties["Version"] : "");
        }

        //Main physical hard drive ID
        /// <summary>
        /// Obtiene el número de Serie del HDD donde radica la Unidad lógica suministrada
        /// </summary>
        /// <param name="driveLetter">Unidad de disco c: d: etc</param>
        /// <returns></returns>
        public static string DiskId(string driveLetter)
        {
            driveLetter = driveLetter.TrimEnd('\\');

            var drives = new ManagementObjectSearcher(new ObjectQuery("select * from Win32_DiskDrive")).Get();

            foreach (var drive in drives)
            {
                var partitions = new ManagementObjectSearcher(new ObjectQuery("ASSOCIATORS OF {Win32_DiskDrive.DeviceID='" + drive["DeviceID"] + "'} WHERE AssocClass = Win32_DiskDriveToDiskPartition")).Get();
                foreach (var partition in partitions)
                {
                    var logicalDisks = new ManagementObjectSearcher(new ObjectQuery("ASSOCIATORS OF {Win32_DiskPartition.DeviceID='" + partition["DeviceID"] + "'} WHERE AssocClass = Win32_LogicalDiskToPartition")).Get();
                    foreach (var logicalDisk in logicalDisks)
                    {
                        if (logicalDisk["DeviceId"].ToString() == driveLetter)
                        {
                            return (string)(drive["Model"] ?? "") + (drive["Manufacturer"] ?? "") + (drive["Signature"] ?? "")
                                   + (drive["TotalHeads"] ?? "") + (drive["SerialNumber"] ?? "");
                        }
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        /// Obtiene las propiedades Físicas del HDD donde radica la Unidad lógica suministrada
        /// </summary>
        /// <param name="driveLetter">Unidad de disco c: d: etc</param>
        /// <returns></returns>
        public static string ServerDiskId(string driveLetter)
        {
            driveLetter = driveLetter.TrimEnd('\\');

            var cmd = "powershell \"Get-WmiObject -Query ''ASSOCIATORS OF {Win32_LogicalDisk.DeviceID=''''"+ driveLetter +"''''} WHERE AssocClass = Win32_LogicalDiskToPartition'' | foreach { wmic diskdrive where ''''Index=$($_.DiskIndex)'''' get /value }\"";

            var properties = ExecuteCmdShell(cmd);
            
            if (!properties.Any()) return string.Empty;

            return (properties.ContainsKey("Model") ? properties["Model"] : "")
                   + (properties.ContainsKey("Manufacturer") ? properties["Manufacturer"] : "")
                   + (properties.ContainsKey("Signature") ? properties["Signature"] : "")
                   + (properties.ContainsKey("SerialNumber") ? properties["SerialNumber"] : "")
                   + (properties.ContainsKey("TotalHeads") ? properties["TotalHeads"] : "");
        }

        //Motherboard ID
        private static string BaseId()
        {
            return Identifier("Win32_BaseBoard", "Model")
            + Identifier("Win32_BaseBoard", "Manufacturer")
            + Identifier("Win32_BaseBoard", "Name")
            + Identifier("Win32_BaseBoard", "SerialNumber");
        }

        private static string ServerBaseId()
        {
            var properties = Identifiers("BaseBoard get Model,Manufacturer,Name,SerialNumber");

            if (!properties.Any()) return string.Empty;

            return (properties.ContainsKey("Model") ? properties["Model"] : "")
                   + (properties.ContainsKey("Manufacturer") ? properties["Manufacturer"] : "")
                   + (properties.ContainsKey("Name") ? properties["Name"] : "")
                   + (properties.ContainsKey("SerialNumber") ? properties["SerialNumber"] : "");
        }

        //Primary video controller ID
        private static string VideoId()
        {
            return Identifier("Win32_VideoController", "DriverVersion")
            + Identifier("Win32_VideoController", "Name");
        }

        //First enabled network card ID
        private static string MacId()
        {
            return Identifier("Win32_NetworkAdapterConfiguration", "MACAddress", "IPEnabled");
        }

        #endregion
    }
}
