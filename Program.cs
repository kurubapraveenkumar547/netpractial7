using Practical_07_Feedback_Management_MVC.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;
using System.Xml.Linq;

namespace Practical_07_Feedback_Management_MVC.Models
{
    public class Feedback
    {
        [Required(ErrorMessage = "Please enter your name.")]
        [StringLength(50)]
        public string Name { get; set; }

        [Required(ErrorMessage = "Please enter your email.")]
        [EmailAddress(ErrorMessage = "Enter a valid email address.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Please select a rating.")]
        [Range(1, 5, ErrorMessage = "Please select a rating from 1 to 5.")]
        public int Rating { get; set; }

        [Required(ErrorMessage = "Please enter your feedback.")]
        [StringLength(500, ErrorMessage = "Feedback cannot exceed 500 characters.")]
        public string Comments { get; set; }
    }
}using System.Web.Mvc;
using Practical_07_Feedback_Management_MVC.Models;

namespace Practical_07_Feedback_Management_MVC.Controllers
{
    public class FeedbackController : Controller
    {
        // GET: Feedback
        public ActionResult Index()
        {
            return View();
        }

        // POST: Feedback
        [HttpPost]
        public ActionResult Index(Feedback feedback)
        {
            if (ModelState.IsValid)
            {
                return View("Result", feedback);
            }
            return View(feedback);
        }
    }
}< !DOCTYPE html >
< html >
< head >
    < meta charset = "utf-8" />
    < meta name = "viewport" content = "width=device-width, initial-scale=1.0" />
    < title > @ViewBag.Title - Feedback Management </ title >
    < style >
        body {
    font - family: Arial, sans - serif;
margin: 0;
    background - color: #f4f4f4;
        }
header {
            background-color: #333;
            color: white;
padding: 20px;
        }
        header h1
{
    margin: 0;
}
nav {
            margin-top: 10px;
        }
        nav a
{
    color: white;
    text-decoration: none;
    margin-right: 20px;
}
main {
            width: 80 %;
margin: 30px auto;
background - color: white;
padding: 25px;
        }
        footer {
            text-align: center;
padding: 15px;
color: #666;
        }
    </ style >
</ head >
< body >
    < header >
        < h1 > Feedback Management System</h1>
        <nav>
            @Html.ActionLink("Feedback", "Index", "Feedback")
        </ nav >
    </ header >
    < main >
        @RenderBody()
    </ main >
    < footer >
        < p > ASP.NET MVC Practical 7</p>
    </footer>
</body>
</html>@model Practical_07_Feedback_Management_MVC.Models.Feedback

<div>
    <h3>Feedback Summary</h3>
    <p><strong>Name:</ strong > @Model.Name </ p >
    < p >< strong > Email:</ strong > @Model.Email </ p >
    < p >< strong > Rating:</ strong > @Model.Rating / 5 </ p >
    < p >< strong > Comments:</ strong > @Model.Comments </ p >
</ div >