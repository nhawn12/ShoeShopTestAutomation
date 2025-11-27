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
using NUnit.Framework.Interfaces;
namespace AddProductToShoppingCart
{
    public class AdminDonHangtest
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
        public void Test1() // kiểm tra đơn hàng sau khi khách hàng đặt sp 
        { 
            //đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            //mua sp 
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(3000);
            //vào giỏ hàng 
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            //bấm đặt hàng cod 
            driver.FindElement(By.XPath("/ html / body / div[2] / table / tbody / tr[5] / td / form[1] / input")).Click();
            Thread.Sleep(3000);

            // Lấy mã đơn hàng từ trang User
            driver.Navigate().GoToUrl("https://localhost:44322/User/Donhang");
            string userOrderCode = driver.FindElement(By.XPath("/html/body/div[2]/div[1]/div/div/table/tbody/tr/td[1]")).Text.Trim();
            Thread.Sleep(3000);

            // Điều hướng đến trang Admin
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
            Thread.Sleep(3000);

            // Kiểm tra xem mã đơn hàng có tồn tại trên trang Admin không
            bool isOrderExist = driver.PageSource.Contains(userOrderCode);
            Thread.Sleep(3000);

            // Kiểm tra kết quả
            Assert.IsTrue(isOrderExist, $"Không tìm thấy mã đơn hàng {userOrderCode} trong Admin!");
        }
        [Test]
        public void Test2() //sau khi đã đặt sp thì người dùng hủy đơn qua admin kiểm tra trạng thái đơn hàng 
        {
            //đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            //mua sp 
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(3000);
            //vào giỏ hàng 
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            //bấm đặt hàng cod 
            driver.FindElement(By.XPath("/ html / body / div[2] / table / tbody / tr[5] / td / form[1] / input")).Click();
            Thread.Sleep(3000);
            // bấm hủy đơn 
            driver.Navigate().GoToUrl("https://localhost:44322/User/Donhang");
            string userOrderCode = driver.FindElement(By.XPath("/html/body/div[2]/div[1]/div/div/table/tbody/tr/td[1]")).Text.Trim(); //lấy mã đơn hàng 
            driver.FindElement(By.XPath("//button[contains(text(), 'Hủy đơn')]")).Click();
            Thread.Sleep(3000);

            // Điều hướng đến trang Admin
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
            Thread.Sleep(3000);

            // Lấy danh sách tất cả các đơn hàng từ bảng
            IReadOnlyCollection<IWebElement> orderRows = driver.FindElements(By.XPath("//table/tbody/tr"));

            // Xử lý mã đơn hàng của User để tránh lỗi khoảng trắng hoặc ký tự thừa
            userOrderCode = System.Text.RegularExpressions.Regex.Match(userOrderCode, @"\d+").Value;
            Console.WriteLine($" Mã đơn hàng từ User (sau khi lọc): {userOrderCode}");

            // Duyệt qua từng đơn hàng để tìm đúng mã
            bool found = false;

            foreach (IWebElement row in orderRows)
            {
                try
                {
                    // Lấy mã đơn hàng trong Admin (lọc số để tránh lỗi so sánh)
                    string adminOrderCode = row.FindElement(By.XPath("./td[1]")).Text.Trim();
                    adminOrderCode = System.Text.RegularExpressions.Regex.Match(adminOrderCode, @"\d+").Value;

                    if (adminOrderCode == userOrderCode) // So sánh với mã đơn hàng từ User
                    {
                        found = true;

                        // Lấy trạng thái của đơn hàng (giả sử trạng thái nằm ở cột 2)
                        string orderStatus = row.FindElement(By.XPath("./td[2]/span")).Text.Trim();

                        if (orderStatus == "Đã hủy")
                        {
                            Console.WriteLine($" Đơn hàng {userOrderCode} đã được hủy thành công trong Admin!");
                            Assert.Pass($"Đơn hàng {userOrderCode} có trạng thái 'Đã hủy'.");
                        }
                        else
                        {
                            Console.WriteLine($"Đơn hàng {userOrderCode} chưa bị hủy! Trạng thái hiện tại: {orderStatus}");
                            Assert.Fail($"Trạng thái của đơn hàng {userOrderCode} không phải 'Đã hủy'.");
                        }
                        break; // Đã tìm thấy đơn hàng, không cần duyệt tiếp
                    }
                }
                catch (NoSuchElementException)
                {
                    Console.WriteLine(" Không tìm thấy một số phần tử, bỏ qua hàng này...");
                }
            }
        }

        [Test]
        public void Test3() //sau khi đã đặt sp thì admin hủy đơn qua người dùng kiểm tra 
        {
            //đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            //mua sp 
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(3000);
            //vào giỏ hàng 
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            //bấm đặt hàng cod 
            driver.FindElement(By.XPath("/ html / body / div[2] / table / tbody / tr[5] / td / form[1] / input")).Click();
            Thread.Sleep(3000);

            // Điều hướng đến trang Admin
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
            string userOrderCode = driver.FindElement(By.XPath("/ html / body / div / div[2] / main / div / table / tbody / tr[2] / td[2]")).Text.Trim(); //lấy mã đơn hàng bên admin
            driver.FindElement(By.CssSelector("a.btn.btn-sm.btn-danger")).Click();

            Thread.Sleep(3000);


            driver.Navigate().GoToUrl("https://localhost:44322/User/Donhang");
            Thread.Sleep(3000);

            // Kiểm tra xem mã đơn hàng có còn trên trang User hay không
            bool isOrderStillExists = driver.PageSource.Contains(userOrderCode);

            // Xác nhận kết quả
            Assert.IsFalse(isOrderStillExists, $" Đơn hàng {userOrderCode} vẫn tồn tại bên User sau khi hủy từ Admin!");
            Console.WriteLine($"Đơn hàng {userOrderCode} không còn trong danh sách User!");
        }

        [Test]
        public void Test4() //sau khi đặt hàng admin sẽ chọn giao hàng và quay lại user kiểm tra trạng thái đơn hàng 
        {
            //đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            //mua sp 
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(3000);
            //vào giỏ hàng 
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            //bấm đặt hàng cod 
            driver.FindElement(By.XPath("/ html / body / div[2] / table / tbody / tr[5] / td / form[1] / input")).Click();
            Thread.Sleep(3000);

            // Điều hướng đến trang Admin
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
            string adminOrderCode = driver.FindElement(By.XPath("/ html / body / div / div[2] / main / div / table / tbody / tr[2] / td[2]")).Text.Trim(); //lấy mã đơn hàng bên admin
            driver.FindElement(By.CssSelector("a.btn.btn-sm.btn-primary")).Click();
            Thread.Sleep(3000);

            // Lọc số từ mã đơn hàng để tránh lỗi so sánh
            adminOrderCode = System.Text.RegularExpressions.Regex.Match(adminOrderCode, @"\d+").Value;
            Console.WriteLine($"Mã đơn hàng từ Admin (sau khi lọc): {adminOrderCode}");

            driver.Navigate().GoToUrl("https://localhost:44322/User/Donhang");
            Thread.Sleep(3000);

            // Lấy danh sách tất cả các đơn hàng từ bảng User
            IReadOnlyCollection<IWebElement> orderRows = driver.FindElements(By.XPath("//table/tbody/tr"));

            bool found = false;

            foreach (IWebElement row in orderRows)
            {
                try
                {
                    // Lấy mã đơn hàng trong User (lọc số để tránh lỗi so sánh)
                    string userOrderCode = row.FindElement(By.XPath("./td[1]")).Text.Trim();
                    userOrderCode = System.Text.RegularExpressions.Regex.Match(userOrderCode, @"\d+").Value;

                    if (userOrderCode == adminOrderCode) // So sánh với mã đơn hàng từ Admin
                    {
                        found = true;

                        // Lấy trạng thái của đơn hàng (giả sử trạng thái nằm ở cột 2)
                        string orderStatus = row.FindElement(By.XPath("./td[7]/span")).Text.Trim();

                        if (orderStatus == "Đang giao hàng")
                        {
                            Console.WriteLine($"Đơn hàng {adminOrderCode} đang được giao hàng!");
                            Assert.Pass($"Đơn hàng {adminOrderCode} có trạng thái 'Đang giao hàng'.");
                        }
                        else
                        {
                            Console.WriteLine($"Đơn hàng {adminOrderCode} chưa được giao! Trạng thái hiện tại: {orderStatus}");
                            Assert.Fail($"Trạng thái của đơn hàng {adminOrderCode} không phải 'Đang giao hàng'.");
                        }
                        break; // Đã tìm thấy đơn hàng, không cần duyệt tiếp
                    }
                }
                catch (NoSuchElementException)
                {
                    Console.WriteLine("Không tìm thấy một số phần tử, bỏ qua hàng này");
                }
            }
        }
        [Test]
        public void Test5()//sau khi đặt hàng admin sẽ chọn giao hàng và quay lại user chọn đã nhận hàng và kiểm tra trạng thái bên trang admin là đã nhận hàng 
        {
            //đăng nhập 
            driver.FindElement(By.LinkText("Đăng nhập")).Click();
            driver.FindElement(By.Id("userMail")).SendKeys("nhan1@gmail.com");
            driver.FindElement(By.Id("password")).SendKeys("nhan1");
            Thread.Sleep(3000);
            driver.FindElement(By.XPath("//input[@value='Đăng nhập']")).Click();
            //mua sp 
            driver.FindElement(By.Id("size-69")).SendKeys("38");
            driver.FindElement(By.XPath("//input[@value='Thêm vào giỏ hàng']")).Click();
            Thread.Sleep(3000);
            //vào giỏ hàng 
            driver.Navigate().GoToUrl("https://localhost:44322/GioHang/GioHang");
            //bấm đặt hàng cod 
            driver.FindElement(By.XPath("/ html / body / div[2] / table / tbody / tr[5] / td / form[1] / input")).Click();
            Thread.Sleep(3000);

            // Điều hướng đến trang Admin
            driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
            string adminOrderCode = driver.FindElement(By.XPath("/ html / body / div / div[2] / main / div / table / tbody / tr[2] / td[2]")).Text.Trim(); //lấy mã đơn hàng bên admin
            driver.FindElement(By.CssSelector("a.btn.btn-sm.btn-primary")).Click();
            Thread.Sleep(3000);

            

            driver.Navigate().GoToUrl("https://localhost:44322/User/Donhang");
            // Lấy danh sách tất cả các đơn hàng từ bảng User
            IReadOnlyCollection<IWebElement> orderRows = driver.FindElements(By.XPath("//table/tbody/tr"));

            // Lọc số từ mã đơn hàng để tránh lỗi so sánh
            adminOrderCode = System.Text.RegularExpressions.Regex.Match(adminOrderCode, @"\d+").Value;
            Console.WriteLine($"Mã đơn hàng từ Admin (sau khi lọc): {adminOrderCode}");
            Thread.Sleep(3000);


            // Duyệt qua từng đơn hàng để tìm đúng mã
            bool found = false;

        foreach (IWebElement row in orderRows)
        {
            try
            {
                // Lấy mã đơn hàng trong User (lọc số để tránh lỗi so sánh)
                string userOrderCode = row.FindElement(By.XPath("./td[1]")).Text.Trim();
                userOrderCode = System.Text.RegularExpressions.Regex.Match(userOrderCode, @"\d+").Value;

                if (userOrderCode == adminOrderCode) // So sánh với mã đơn hàng từ Admin
                {
                    found = true;

                    // Bấm nút "Đã nhận hàng" trong User
                    row.FindElement(By.XPath(".//button[contains(text(), 'Đã nhận hàng')]")).Click();
                    Thread.Sleep(3000);
                    Console.WriteLine($" Đã bấm 'Đã nhận hàng' cho đơn {userOrderCode}!");

                    break; // Đã tìm thấy đơn hàng, không cần duyệt tiếp
                }
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine(" Không tìm thấy một số phần tử, bỏ qua hàng này...");
            }
        }

        // Điều hướng lại trang Admin để kiểm tra trạng thái
        driver.Navigate().GoToUrl("https://localhost:44322/Admin/Donhangs");
        Thread.Sleep(4000);

        // Lấy danh sách tất cả các đơn hàng từ bảng Admin
        IReadOnlyCollection<IWebElement> adminRows = driver.FindElements(By.XPath("//table/tbody/tr"));

        found = false;

        foreach (IWebElement row in adminRows)
        {
            try
            {
                // Lấy mã đơn hàng trong Admin
                string adminOrderCheck = row.FindElement(By.XPath("./td[1]")).Text.Trim();
                adminOrderCheck = System.Text.RegularExpressions.Regex.Match(adminOrderCheck, @"\d+").Value;

                if (adminOrderCheck == adminOrderCode) // So sánh mã đơn hàng
                {
                    found = true;

                    // Kiểm tra trạng thái đơn hàng (giả sử trạng thái nằm ở cột 2)
                    string orderStatus = row.FindElement(By.XPath("./td[2]/span")).Text.Trim();

                    if (orderStatus == "Đã nhận hàng")
                    {
                        Console.WriteLine($" Đơn hàng {adminOrderCode} đã được cập nhật thành 'Đã nhận hàng' trong Admin!");
                        Assert.Pass($"Đơn hàng {adminOrderCode} có trạng thái 'Đã nhận hàng'.");
                    }
                    else
                    {
                        Console.WriteLine($" Đơn hàng {adminOrderCode} chưa cập nhật! Trạng thái hiện tại: {orderStatus}");
                        Assert.Fail($"Trạng thái của đơn hàng {adminOrderCode} không phải 'Đã nhận hàng'.");
                    }
                    break; // Đã tìm thấy đơn hàng, không cần duyệt tiếp
                }
            }
            catch (NoSuchElementException)
            {
                Console.WriteLine("⚠ Không tìm thấy một số phần tử, bỏ qua hàng này...");
            }
        }


        }

            [TearDown]
        public void TearDown()
        {
            driver.Quit();
        }
    }
}