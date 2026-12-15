using System;
using System.Collections.Generic;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace ASM.Pages
{
    public abstract class BasePage
    {
        protected IWebDriver driver;
        protected WebDriverWait wait;

        protected BasePage(IWebDriver driver, int timeoutSeconds = 10)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(timeoutSeconds));
            this.wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
        }

        protected IWebElement Tim(By locator)
        {
            return wait.Until(d =>
            {
                var element = d.FindElements(locator).FirstOrDefault(e => e.Displayed && e.Enabled);
                return element;
            })!;
        }

        protected IReadOnlyCollection<IWebElement> TimNhieu(By locator)
        {
            wait.Until(d => d.FindElements(locator).Count > 0);
            return driver.FindElements(locator);
        }

        protected void EnterText(By locator, string text)
        {
            var element = Tim(locator);
            element.Clear();
            if (!string.IsNullOrEmpty(text))
            {
                element.SendKeys(text);
            }
        }

        protected void ClickElement(By locator)
        {
            Tim(locator).Click();
        }

        // Cho sau khi click den khi trang/DOM dat trang thai mong muon (tranh click hut khi React render song song)
        protected void ClickUntil(By locator, Func<IWebDriver, bool> postCondition)
        {
            var deadline = DateTime.UtcNow + wait.Timeout;
            int attempt = 0;
            while (true)
            {
                if (!TryEvaluateCondition(postCondition))
                {
                    if (attempt == 0)
                    {
                        ClickElement(locator);
                    }
                    else
                    {
                        ((IJavaScriptExecutor)driver).ExecuteScript("arguments[0].click();", Tim(locator));
                    }
                    attempt++;
                }

                var remaining = deadline - DateTime.UtcNow;
                var stepTimeout = remaining < TimeSpan.FromSeconds(2) ? remaining : TimeSpan.FromSeconds(2);
                if (stepTimeout <= TimeSpan.Zero)
                {
                    stepTimeout = TimeSpan.FromMilliseconds(200);
                }

                var stepWait = new WebDriverWait(driver, stepTimeout);
                stepWait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
                try
                {
                    if (stepWait.Until(postCondition))
                    {
                        return;
                    }
                }
                catch (WebDriverTimeoutException)
                {
                    if (DateTime.UtcNow >= deadline)
                    {
                        throw;
                    }
                }
            }
        }

        private bool TryEvaluateCondition(Func<IWebDriver, bool> condition)
        {
            try
            {
                return condition(driver);
            }
            catch (NoSuchElementException)
            {
                return false;
            }
            catch (StaleElementReferenceException)
            {
                return false;
            }
        }
    }
}
