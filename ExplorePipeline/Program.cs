using System.Diagnostics;

namespace ExplorePipeline
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            var app = builder.Build();
            //app.Use(Middleware);
            app.Use(Middleware2);
            //app.Use(Middleware3);
            await app.RunAsync();

        }

        public static async Task Middleware3(HttpContext context, RequestDelegate requestDelegate)
        {
            await context.Response.WriteAsync(Environment.NewLine);
            var url = context.Request.Path;
            await context.Response.WriteAsync($"{url}");
            await requestDelegate(context);
        }


        // Func<HttpContext, Func<Task>, Task>
        public static async Task Middleware2(HttpContext context,Func<Task> next)
        {
            await context.Response.WriteAsync("Hello");
            await next();
        }
        public static RequestDelegate Middleware(RequestDelegate request)
        {
            RequestDelegate requestDelegate = async (context) =>
            {
               await context.Response.WriteAsync("<h1>First middleware</h1>");
               await context.Response.WriteAsync(Environment.NewLine);
                await request(context);
            };

            return requestDelegate;
        }

    }

    [DebuggerDisplay("{B} is great")]
    public class WhatToDisplay
    {
        public string A { get; set; }
        public int B { get; set; }
    }
    
}
