using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.BiDi.Modules.Session;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Support.UI;
using System;
using System.Threading;
namespace VinaShoseShop.UnitTests_
{
    public class AdminQLNhanHang
    {

        IWebDriver driver;
        WebDriverWait wait;
        [SetUp]
        public void Setup()
        {
            driver = new EdgeDriver();
            driver.Url = "https://localhost:44322/Admin/Hangsanxuats/Index";
            driver.Navigate();
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(5));
        }

        [Test, Order(1)]
        public void Test_TimKiemNhanHang()
        {
            // Nhập từ khóa tìm kiếm
            var searchBox = driver.FindElement(By.Id("searchInput"));
            searchBox.SendKeys("Nike");
            searchBox.SendKeys(Keys.Enter);
            Thread.Sleep(2000);

            // Kiểm tra kết quả tìm kiếm
            Assert.IsTrue(driver.PageSource.Contains("Nike"), "Không tìm thấy kết quả phù hợp!");

            searchBox.Clear();
            searchBox.SendKeys("Adidas");
            searchBox.SendKeys(Keys.Enter);
            Thread.Sleep(2000);
            Assert.IsTrue(driver.PageSource.Contains("Adidas"), "Không tìm thấy sản phẩm Adidas!");

            searchBox.Clear();
            searchBox.SendKeys("Puma");
            searchBox.SendKeys(Keys.Enter);
            Thread.Sleep(2000);
            Assert.IsTrue(driver.PageSource.Contains("Puma"), "Không tìm thấy sản phẩm Puma!");
        }
        [Test, Order(3)]
        public void Test_SuaKieuDang() 
        {
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Hangsanxuats");
            
            var editButton = driver.FindElement(By.XPath("//td[contains(text(),'Predator')]/following-sibling::td/a[contains(text(),'Sửa')]"));
            editButton.Click();
            Thread.Sleep(2000); 

            
            var nameInput = driver.FindElement(By.Id("Tenhang"));
            nameInput.Clear();
            nameInput.SendKeys("Predator Pro");

            
            var saveButton = driver.FindElement(By.CssSelector("input[type='submit']"));
            saveButton.Click();
            Thread.Sleep(2000); 

            
            Assert.IsTrue(driver.PageSource.Contains("Predator Pro"), "Tên kiểu dáng không được cập nhật!");

            
            driver.Navigate().GoToUrl("https://localhost:44322/Home/Index");
            Thread.Sleep(2000);

            
            Assert.IsTrue(driver.PageSource.Contains("Predator Pro"), "Kiểu dáng mới không xuất hiện trên trang chủ!");

        }

        [Test, Order(4)]
        public void Test_XoaKieuDang()
        {
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Hangsanxuats");
            
            var deleteButton = driver.FindElement(By.XPath("/html/body/div/div[2]/main/div/table/tbody/tr[5]/td[4]/a[2]"));
            deleteButton.Click();
            Thread.Sleep(2000); 

            
            var confirmDeleteButton = driver.FindElement(By.CssSelector("input[type='submit']"));
            confirmDeleteButton.Click();
            Thread.Sleep(2000);

           
            Assert.IsFalse(driver.PageSource.Contains("Predator Pro"), "Sản phẩm vẫn tồn tại sau khi xóa!");

            
            driver.Navigate().GoToUrl("https://localhost:44322/Home/Index");
            Thread.Sleep(2000);

            
            Assert.IsFalse(driver.PageSource.Contains("Predator Pro"), "Kiểu dáng vẫn xuất hiện trên trang chủ sau khi xóa!");
        }
        [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }

    }
}