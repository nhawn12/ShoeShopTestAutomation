using OpenQA.Selenium;
using static System.Collections.Specialized.BitVector32;
using static System.Net.WebRequestMethods;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.BiDi.Communication;
using OpenQA.Selenium.Edge;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework.Interfaces;
namespace ShoppingCart
{
    public class TestShoppingCart
    {
        IWebDriver driver;
        [SetUp]
        public void Setup()
        {
            driver = new EdgeDriver();
            driver.Url = "https://localhost:44322/Home/Index";
            driver.Navigate();
        }
        [Test]
        public void Test1() //vào chỉnh sữa giỏ hàng
        {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("/html/body/div[1]/div[1]/div/div[3]/a[1]/i")).Click();
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            IWebElement elm = driver.FindElement(By.XPath("/html/body/div[2]/table/tbody/tr[4]/td/a"));
            Assert.That(elm.Text == "Chỉnh sửa giỏ hàng");
        }
        [Test]
        public void Test2() //xóa sp ra khỏi giõ hàng 
        {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            // Thêm sản phẩm vào giỏ hàng trước
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(1000);
            
            // Xóa sản phẩm
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/SuaGioHang");
            driver.FindElement(By.XPath("/html/body/div[2]/table/tbody/tr[2]/td[8]/a")).Click();
            Thread.Sleep(1000);           
        }
        [Test]
        public void Test3() //chỉnh sữa tăng số lượng lên 2
        {
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(1000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            // Thêm sản phẩm vào giỏ hàng trước
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(1000);

            // Xóa sản phẩm
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/SuaGioHang");

            IWebElement quantityInput = driver.FindElement(By.XPath("/html/body/div[2]/table/tbody/tr[2]/td[6]/input"));

            // Xóa giá trị cũ
            quantityInput.Clear();

            // Nhập số lượng mới
            quantityInput.SendKeys("2");

            driver.FindElement(By.XPath("//input[@value='Cập nhật']")).Click();
            Thread.Sleep(1000);
        }

        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}