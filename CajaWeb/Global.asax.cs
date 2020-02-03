using System;
using System.Web.Routing;

namespace CajaWeb {
		public class Global_asax : System.Web.HttpApplication {
			void Application_Start(object sender, EventArgs e) {
				DevExpress.Web.ASPxClasses.ASPxWebControl.CallbackError += Application_Error;
                RouteTable.Routes.MapHubs();
			}

			void Application_End(object sender, EventArgs e) {
				// Code that runs on application shutdown
			}

			void Application_Error(object sender, EventArgs e) {
                // Code that runs when an unhandled error occurs
                Server.Transfer("PaginaErrorSinMaster.aspx");
                //// Get the exception object.
                //Exception exc = Server.GetLastError();

                //// Handle HTTP errors
                //if (exc.GetType() == typeof(HttpException))
                //{
                //    // The Complete Error Handling Example generates
                //    // some errors using URLs with "NoCatch" in them;
                //    // ignore these here to simulate what would happen
                //    // if a global.asax handler were not implemented.
                //    if (exc.Message.Contains("NoCatch") || exc.Message.Contains("maxUrlLength"))
                //        return;

                //    //Redirect HTTP errors to HttpError page
                //    Server.Transfer("PaginaErrorSinMaster.aspx");
                //}

                //// For other kinds of errors give the user some information
                //// but stay on the default page
                //Response.Write("<h2>Error Global en la Página</h2>\n");
                //Response.Write("<p>" + exc.GetBaseException() + "</p>\n");
                ////Response.Write("Return to the <a href='Default.aspx'>" + "Default Page</a>\n");

                //// Clear the error from the server
                //Server.ClearError();
			}

			void Session_Start(object sender, EventArgs e) {
				// Code that runs when a new session is started
			}

			void Session_End(object sender, EventArgs e) {
				// Code that runs when a session ends. 
				// Note: The Session_End event is raised only when the sessionstate mode
				// is set to InProc in the Web.config file. If session mode is set to StateServer 
				// or SQLServer, the event is not raised.
			}
		}
	}