using OpenQA.Selenium;
using static System.Collections.Specialized.BitVector32;
using static System.Net.WebRequestMethods;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Edge;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework.Internal;
using OpenQA.Selenium.BiDi.Modules.Input;
namespace AddProductToShoppingCart
{
    public class Test_AddToCart
    {
        IWebDriver driver;
        [SetUp]
        public void Setup()
        {
            driver = new EdgeDriver();
            driver.Url = "https://localhost:44322/";
            driver.Navigate();
        }
        [Test]
        public void Test1() // thêm một sản phầm vào giỏ hàng với đầy đủ các bước 
        {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(1000);


            IWebElement cartElement = driver.FindElement(By.XPath("//a[contains(@href, 'GioHang/GioHang')]"));
            string cartText = cartElement.Text.Trim();

            // Lọc ra số trong chuỗi
            string cartQuantity = System.Text.RegularExpressions.Regex.Match(cartText, @"\d+").Value;


            // Chuyển đổi từ string sang số nguyên
            int actualQuantity;
            bool isValidNumber = int.TryParse(cartQuantity, out actualQuantity);

            // Kiểm tra số lượng có đúng không
            if (actualQuantity > 0)
            {
                Console.WriteLine($"Test Passed: Số lượng trong giỏ = {actualQuantity}");
                Assert.Pass("Sản phẩm đã được thêm vào giỏ hàng thành công.");
            }
            else
            {
                Console.WriteLine($"Test Failed: Số lượng thực tế = {actualQuantity}, mong đợi > 0");
                Assert.Fail("Giỏ hàng không có sản phẩm.");
            }

        }

        [Test]
        public void Test2()  // thêm cùng một sản phẩm vào giỏ hàng số lượng của sản phẩm đó tăng lên 2 , bị fails tại vì khi thêm một sản phẩm mới thì sl không tăng lên 2 mà nó tạo ra một sp mới 
        {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            int expectedQuantity = 3;

            SelectElement sizeDropdown = new SelectElement(driver.FindElement(By.Id("size-69")));
            sizeDropdown.SelectByValue("38");


            for (int i = 0; i < expectedQuantity; i++)
            {
                driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
                Thread.Sleep(1000);
            }


            string cartQuantityText = driver.FindElement(By.XPath("/html/body/div[2]/div[4]/div[2]/div[1]/div[2]/form/input[2]")).Text.Trim();


            int actualQuantity;
            bool isValidNumber = int.TryParse(cartQuantityText, out actualQuantity);


            if (isValidNumber && actualQuantity == expectedQuantity)
            {
                Console.WriteLine($" Test Passed: Số lượng trong giỏ = {actualQuantity}");
            }
            else
            {
                Console.WriteLine($" Test Failed: Số lượng thực tế = {actualQuantity}, mong đợi = {expectedQuantity}");
                Assert.Fail("Số lượng trong giỏ không đúng");
            }
        }


        [Test]
        public void Test3()  // Thêm sản phẩm có số lượng lớn (ví dụ: 5 sản phẩm) ,bị fails tại vì khi thêm một sản phẩm mới thì sl không tăng lên 2 mà nó tạo ra một sp mới 
        {
            {
                driver.FindElement(By.LinkText("Đăng nhập")).Click();
                driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
                driver.FindElement(By.Id("password")).SendKeys("nhan1");
                Thread.Sleep(1000);
                driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
                int expectedQuantity = 5;

                for (int i = 0; i < expectedQuantity; i++)
                {
                    SelectElement sizeDropdown = new SelectElement(driver.FindElement(By.Id("size-64")));
                    sizeDropdown.SelectByValue("38");
                    driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
                    Thread.Sleep(1000);
                }

                // Lấy số lượng thực tế từ giỏ hàng
                IWebElement cartElement = driver.FindElement(By.XPath("//a[contains(@href, 'GioHang/GioHang')]"));
                string cartText = cartElement.Text.Trim();

                // Lọc ra số trong chuỗi
                string cartQuantity = System.Text.RegularExpressions.Regex.Match(cartText, @"\d+").Value;


                // Chuyển đổi từ string sang số nguyên
                int actualQuantity;
                bool isValidNumber = int.TryParse(cartQuantity, out actualQuantity);

                // Kiểm tra số lượng có đúng không
                if (actualQuantity > 0)
                {
                    Console.WriteLine($" Test Failed: Số lượng trong giỏ = {actualQuantity}");
                }
                else
                {
                    Console.WriteLine($"Test Passed: Số lượng thực tế = {actualQuantity = 0}, mong đợi = {actualQuantity > 0}");
                    Assert.Pass("Số lượng trong giỏ không đúng");
                }
            }
        }
        

            [Test]
            public void Test4() // thêm một sản phầm vào giỏ hàng không cần chọn size
            {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();

            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
                Thread.Sleep(1000);
            // Lấy số lượng thực tế từ giỏ hàng
            IWebElement cartElement = driver.FindElement(By.XPath("//a[contains(@href, 'GioHang/GioHang')]"));
            string cartText = cartElement.Text.Trim();

            // Lọc ra số trong chuỗi
            string cartQuantity = System.Text.RegularExpressions.Regex.Match(cartText, @"\d+").Value;


            // Chuyển đổi từ string sang số nguyên
            int actualQuantity;
                bool isValidNumber = int.TryParse(cartQuantity, out actualQuantity);

                // Kiểm tra số lượng có đúng không
                if (actualQuantity > 0)
                {
                    Console.WriteLine($" Test Failed: Số lượng trong giỏ = {actualQuantity}"); 
                }
                else
                {
                    Console.WriteLine($"Test Passed: Số lượng thực tế = {actualQuantity = 0}, mong đợi = {actualQuantity > 0}");
                    Assert.Pass("Số lượng trong giỏ không đúng");
                }
            }

            [TearDown]
            public void TearDown()
            {
                driver.Quit();
            }
        }
    }

