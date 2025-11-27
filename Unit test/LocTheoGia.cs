using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Threading;

namespace Unit_test
{
    public class LocTheoGia
    {
        private IWebDriver driver;

        [SetUp]
        public void Setup()
        {
            driver = new ChromeDriver();
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://localhost:44322/Sanpham/Index");
        }

        [Test]
        public void Test_FilterByPrice()
        {
            try
            {
                IWebElement minPrice = driver.FindElement(By.Id("minPrice1"));
                minPrice.Clear();
                minPrice.SendKeys("500000");


                IWebElement maxPrice = driver.FindElement(By.Id("maxPrice1"));
                maxPrice.Clear();
                maxPrice.SendKeys("1000000");

                IWebElement searchButton = driver.FindElement(By.Id("searchButton1"));
                searchButton.Click();

                Thread.Sleep(2000);

                var products = driver.FindElements(By.ClassName("product-card"));

                Assert.IsTrue(products.Count > 0, "Không có sản phẩm nào sau khi lọc!");

                foreach (var product in products)
                {
                    try
                    {
                        IWebElement priceElement = product.FindElement(By.XPath(".//span[contains(text(), 'Giá:')]"));
                        string priceText = priceElement.Text.Replace("Giá: ", "").Replace(" đ", "").Replace(",", "").Trim();

                        if (decimal.TryParse(priceText, out decimal price))
                        {
                            Assert.IsTrue(price >= 500000 && price <= 1000000, $"Sản phẩm có giá {price} nằm ngoài khoảng lọc");
                        }
                    }
                    catch (NoSuchElementException)
                    {
                        Assert.Fail("Không tìm thấy giá sản phẩm trong sản phẩm hiển thị");
                    }
                }

                Console.WriteLine($"{products.Count} sản phẩm hợp lệ được hiển thị.");
            }
            catch (NoSuchElementException e)
            {
                Assert.Fail("Không tìm thấy phần tử trên trang: " + e.Message);
            }
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}

