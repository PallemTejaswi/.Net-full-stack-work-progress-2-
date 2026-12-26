
using System;
using System.Collections.Generic;
using HttpResponseHandler.Exceptions;
using HttpResponseHandler.Models;

namespace HttpResponseHandler.Services
{
    public class HttpResponseService
    {
        private static int totalRequests;
        private static int successfulResponses;
        private static int redirectionResponses;
        private static int clientErrors;
        private static int serverErrors;

        private readonly List<ApiResponse> requestHistory = new();

        // Process HTTP request
        public void ProcessRequest(int statusCode)
        {
            totalRequests++;

            string url = "https://api.example.com/users/1";

            try
            {
                HandleResponse(statusCode, url);
            }
            catch (HttpResponseException ex)
            {
                requestHistory.Add(new ApiResponse(
                    ex.StatusCode,
                    ex.StatusName,
                    ex.Message,
                    null,
                    ex.Timestamp
                ));

                // Rethrow the exception
                throw;
            }
        }

        // Handle HTTP status codes
        public void HandleResponse(int statusCode, string url)
        {
            switch (statusCode)
            {
                case 200:
                    successfulResponses++;
                    DisplayResponse(new ApiResponse(
                        200, "OK", "Request completed successfully.",
                        new { UserId = 1, Name = "Tejaswi" }, DateTime.Now));
                    break;

                case 201:
                    successfulResponses++;
                    DisplayResponse(new ApiResponse(
                        201, "Created", "Resource created successfully.",
                        new { Id = 101 }, DateTime.Now));
                    break;

                case 202:
                    successfulResponses++;
                    DisplayResponse(new ApiResponse(
                        202, "Accepted", "Request accepted for processing.",
                        null, DateTime.Now));
                    break;

                case 204:
                    successfulResponses++;
                    DisplayResponse(new ApiResponse(
                        204, "No Content", "Request successful. No content returned.",
                        null, DateTime.Now));
                    break;

                case 301:
                    redirectionResponses++;
                    throw new MovedPermanentlyException(
                        url, "https://api.example.com/new-users");

                case 302:
                    redirectionResponses++;
                    throw new FoundRedirectException(
                        url, "https://api.example.com/temporary");

                case 303:
                    redirectionResponses++;
                    throw new SeeOtherException(
                        url, "https://api.example.com/other");

                case 307:
                    redirectionResponses++;
                    throw new TemporaryRedirectException(
                        url, "https://api.example.com/temp");

                case 308:
                    redirectionResponses++;
                    throw new PermanentRedirectException(
                        url, "https://api.example.com/permanent");

                case 304:
                    redirectionResponses++;
                    DisplayResponse(new ApiResponse(
                        304, "Not Modified",
                        "Cached response can be reused.",
                        "Cached Data", DateTime.Now));
                    break;

                case 400:
                    clientErrors++;
                    throw new BadRequestException(url);

                case 401:
                    clientErrors++;
                    throw new UnauthorizedException(url);

                case 403:
                    clientErrors++;
                    throw new ForbiddenException(url);

                case 404:
                    clientErrors++;
                    throw new NotFoundException(url);

                case 405:
                    clientErrors++;
                    throw new MethodNotAllowedException(url);

                case 408:
                    clientErrors++;
                    throw new RequestTimeoutException(url);

                case 409:
                    clientErrors++;
                    throw new ConflictException(url);

                case 422:
                    clientErrors++;
                    throw new UnprocessableContentException(url);

                case 429:
                    clientErrors++;
                    throw new TooManyRequestsException(url);

                case 500:
                    serverErrors++;
                    throw new InternalServerErrorException(url);

                case 501:
                    serverErrors++;
                    throw new HttpResponseHandler.Exceptions.NotImplementedException(url);

                case 502:
                    serverErrors++;
                    throw new BadGatewayException(url);

                case 503:
                    serverErrors++;
                    throw new ServiceUnavailableException(url);

                case 504:
                    serverErrors++;
                    throw new GatewayTimeoutException(url);

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(statusCode),
                        "Unsupported HTTP status code.");
            }
        }

        // Display and store successful response
        public void DisplayResponse(ApiResponse response)
        {
            requestHistory.Add(response);

            Console.WriteLine("\n--- API RESPONSE ---");
            Console.WriteLine(response);
        }

        // Display request history
        public void DisplayHistory()
        {
            Console.WriteLine("\n--- REQUEST HISTORY ---");

            if (requestHistory.Count == 0)
            {
                Console.WriteLine("No request history available.");
                return;
            }

            foreach (var response in requestHistory)
            {
                Console.WriteLine(response);
            }
        }

        // Validate request
        public void ValidateRequest(string requestData)
        {
            if (string.IsNullOrWhiteSpace(requestData))
            {
                throw new BadRequestException(
                    "https://api.example.com/validate");
            }

            Console.WriteLine("Request validation successful.");
        }

        // Authenticate user
        public void AuthenticateUser(string username, string password)
        {
            if (username != "admin" || password != "admin123")
            {
                throw new UnauthorizedException(
                    "https://api.example.com/login");
            }

            Console.WriteLine("User authentication successful.");
        }

        // Authorize user
        public void AuthorizeUser(string role)
        {
            if (role != "Admin")
            {
                throw new ForbiddenException(
                    "https://api.example.com/admin");
            }

            Console.WriteLine("User authorization successful.");
        }

        // Find resource
        public void FindResource(string resourceUrl)
        {
            if (string.IsNullOrWhiteSpace(resourceUrl))
            {
                throw new NotFoundException(
                    "https://api.example.com/resource");
            }

            Console.WriteLine("Resource found successfully.");
            Console.WriteLine("Resource URL: " + resourceUrl);
        }

        // Redirect request
        public string RedirectRequest(string oldUrl, string newUrl)
        {
            Console.WriteLine("Redirecting request...");
            Console.WriteLine("Old URL: " + oldUrl);
            Console.WriteLine("New URL: " + newUrl);

            return newUrl;
        }

        // Response statistics
        public (int Total, int Successful, int Redirection,
                int ClientErrors, int ServerErrors)
            GetResponseStatistics()
        {
            return (
                totalRequests,
                successfulResponses,
                redirectionResponses,
                clientErrors,
                serverErrors
            );
        }
    }
}
