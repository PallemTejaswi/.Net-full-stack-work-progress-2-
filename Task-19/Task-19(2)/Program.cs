
using System;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Services;

namespace HttpResponseHandler
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HttpResponseService service = new HttpResponseService();
            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n==================================");
                Console.WriteLine("     HTTP RESPONSE HANDLER");
                Console.WriteLine("==================================");
                Console.WriteLine("1. Successful Response");
                Console.WriteLine("2. Redirection Response");
                Console.WriteLine("3. Client-Side Error");
                Console.WriteLine("4. Server-Side Error");
                Console.WriteLine("5. Custom HTTP Status");
                Console.WriteLine("6. Request History");
                Console.WriteLine("7. Response Statistics");
                Console.WriteLine("8. Exit");
                Console.Write("\nEnter your choice: ");

                string? choice = Console.ReadLine()?.Trim();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine("\n1. 200 OK");
                            Console.WriteLine("2. 201 Created");
                            Console.WriteLine("3. 202 Accepted");
                            Console.WriteLine("4. 204 No Content");
                            Console.Write("Select status: ");

                            if (int.TryParse(Console.ReadLine(), out int successChoice))
                            {
                                int[] codes = { 200, 201, 202, 204 };

                                if (successChoice >= 1 && successChoice <= 4)
                                    service.ProcessRequest(codes[successChoice - 1]);
                                else
                                    Console.WriteLine("Invalid selection.");
                            }
                            break;

                        case "2":
                            Console.WriteLine("\n1. 301 Moved Permanently");
                            Console.WriteLine("2. 302 Found");
                            Console.WriteLine("3. 303 See Other");
                            Console.WriteLine("4. 307 Temporary Redirect");
                            Console.WriteLine("5. 308 Permanent Redirect");
                            Console.Write("Select status: ");

                            if (int.TryParse(Console.ReadLine(), out int redirectChoice))
                            {
                                int[] codes = { 301, 302, 303, 307, 308 };

                                if (redirectChoice >= 1 && redirectChoice <= 5)
                                    service.ProcessRequest(codes[redirectChoice - 1]);
                                else
                                    Console.WriteLine("Invalid selection.");
                            }
                            break;

                        case "3":
                            Console.WriteLine("\n1. 400 Bad Request");
                            Console.WriteLine("2. 401 Unauthorized");
                            Console.WriteLine("3. 403 Forbidden");
                            Console.WriteLine("4. 404 Not Found");
                            Console.WriteLine("5. 405 Method Not Allowed");
                            Console.WriteLine("6. 408 Request Timeout");
                            Console.WriteLine("7. 409 Conflict");
                            Console.WriteLine("8. 422 Unprocessable Content");
                            Console.WriteLine("9. 429 Too Many Requests");
                            Console.Write("Select status: ");

                            if (int.TryParse(Console.ReadLine(), out int clientChoice))
                            {
                                int[] codes = { 400, 401, 403, 404, 405, 408, 409, 422, 429 };

                                if (clientChoice >= 1 && clientChoice <= 9)
                                    service.ProcessRequest(codes[clientChoice - 1]);
                                else
                                    Console.WriteLine("Invalid selection.");
                            }
                            break;

                        case "4":
                            Console.WriteLine("\n1. 500 Internal Server Error");
                            Console.WriteLine("2. 501 Not Implemented");
                            Console.WriteLine("3. 502 Bad Gateway");
                            Console.WriteLine("4. 503 Service Unavailable");
                            Console.WriteLine("5. 504 Gateway Timeout");
                            Console.Write("Select status: ");

                            if (int.TryParse(Console.ReadLine(), out int serverChoice))
                            {
                                int[] codes = { 500, 501, 502, 503, 504 };

                                if (serverChoice >= 1 && serverChoice <= 5)
                                    service.ProcessRequest(codes[serverChoice - 1]);
                                else
                                    Console.WriteLine("Invalid selection.");
                            }
                            break;

                        case "5":
                            Console.Write("Enter HTTP status code: ");

                            if (int.TryParse(Console.ReadLine(), out int customCode))
                                service.ProcessRequest(customCode);
                            else
                                Console.WriteLine("Invalid status code.");
                            break;

                        case "6":
                            service.DisplayHistory();
                            break;

                        case "7":
                            var statistics = service.GetResponseStatistics();

                            Console.WriteLine("\n--- RESPONSE STATISTICS ---");
                            Console.WriteLine("Total Requests: " + statistics.Total);
                            Console.WriteLine("Successful: " + statistics.Successful);
                            Console.WriteLine("Redirection: " + statistics.Redirection);
                            Console.WriteLine("Client Errors: " + statistics.ClientErrors);
                            Console.WriteLine("Server Errors: " + statistics.ServerErrors);
                            break;

                        case "8":
                            exit = true;
                            Console.WriteLine("Exiting HTTP Response Handler...");
                            continue;

                        default:
                            Console.WriteLine("Invalid menu choice. Try again.");
                            break;
                    }
                }
                catch (UnauthorizedException ex) when (ex.StatusCode == 401)
                {
                    Console.WriteLine("\nAuthentication Filter: " + ex.Message);
                }
                catch (TooManyRequestsException ex) when (ex.StatusCode == 429)
                {
                    Console.WriteLine("\nRate Limit Filter: " + ex.Message);
                }
                catch (ServiceUnavailableException ex) when (ex.StatusCode == 503)
                {
                    Console.WriteLine("\nService Availability Filter: " + ex.Message);
                }
                catch (GatewayTimeoutException ex) when (ex.StatusCode == 504)
                {
                    Console.WriteLine("\nGateway Timeout Filter: " + ex.Message);
                }
                catch (RedirectionException ex)
                {
                    Console.WriteLine("\n--- REDIRECTION EXCEPTION ---");
                    Console.WriteLine("Status: " + ex.StatusCode);
                    Console.WriteLine("Name: " + ex.StatusName);
                    Console.WriteLine("Message: " + ex.Message);
                    Console.WriteLine("Redirect URL: " + ex.RedirectUrl);
                }
                catch (ClientErrorException ex)
                {
                    Console.WriteLine("\n--- CLIENT ERROR ---");
                    Console.WriteLine("Status: " + ex.StatusCode);
                    Console.WriteLine("Name: " + ex.StatusName);
                    Console.WriteLine("Message: " + ex.Message);
                }
                catch (ServerErrorException ex)
                {
                    Console.WriteLine("\n--- SERVER ERROR ---");
                    Console.WriteLine("Status: " + ex.StatusCode);
                    Console.WriteLine("Name: " + ex.StatusName);
                    Console.WriteLine("Message: " + ex.Message);
                }
                catch (HttpResponseException ex)
                {
                    Console.WriteLine("\nHTTP Error: " + ex.Message);
                }
                catch (ArgumentOutOfRangeException ex)
                {
                    Console.WriteLine("\nInvalid HTTP Status: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("\nUnexpected Error: " + ex.Message);
                }
                finally
                {
                    if (!exit)
                    {
                        Console.WriteLine("\nRequest execution completed.");
                        Console.WriteLine("Timestamp: " + DateTime.Now);
                        Console.WriteLine("Total Requests: " +
                            service.GetResponseStatistics().Total);
                    }
                }
            }

            Console.WriteLine("\nApplication closed successfully.");
        }
    }
}
