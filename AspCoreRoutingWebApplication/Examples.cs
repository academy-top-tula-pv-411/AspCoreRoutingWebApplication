namespace AspCoreRoutingWebApplication
{
    public static class Examples
    {

        public static void MapRoutingExample(WebApplication app)
        {
            List<string> names = new() { "Bobby", "Tommy", "Jimmy" };

            app.Map("/", () => "Home Page");
            app.Map("/about", AboutPage);
            app.Map("/contact", () => "Contact Page");
            app.Map("/product/{category:alpha}/{id?}",
                (string category, int? id) => $"Product category {category} id {id}");

            app.Map("/user/{id:int:length(1, 3):range(0,555)=0}", (int id) => $"User {names[id]}");

            app.Map("/time", (ITimeService timeSedrvice) => $"Time: {timeSedrvice.GetTime()}");
        }

        static string AboutPage()
        {
            return "About Page";
        }
    }


    interface ITimeService
    {
        string GetTime();
    }

    class LongTimeService : ITimeService
    {
        public string GetTime()
        {
            return DateTime.Now.ToLongTimeString();
        }
    }
}
