using BetssonChallenge.Pages;
using TechTalk.SpecFlow;
using static BetssonChallenge.Drivers.AppiumDriverManager;

namespace BetssonChallenge.Utils
{
    public abstract class StepDefinitions
    {
        protected readonly ScenarioContext Context;

        protected StepDefinitions(ScenarioContext context)
        {
            Context = context;
        }

        protected LoginPage LoginPage => GetOrCreatePage<LoginPage>();
        protected ProductsPage ProductsPage => GetOrCreatePage<ProductsPage>();
        protected CartPage CartPage => GetOrCreatePage<CartPage>();
        protected CheckoutPage CheckoutPage => GetOrCreatePage<CheckoutPage>();

        private T GetOrCreatePage<T>() where T : BasePage
        {
            var key = typeof(T).Name;
            if (!Context.TryGetValue(key, out T? page))
            {
                page = (T)Activator.CreateInstance(typeof(T), Driver)!;
                Context[key] = page;
            }
            return page;
        }
    }
}
