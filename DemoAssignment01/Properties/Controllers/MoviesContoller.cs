using Microsoft.AspNetCore.Mvc;
using System.Security.Cryptography.X509Certificates;

namespace DemoAssignment01.Properties.Controllers
{
    public class MoviesController : Controller
    {
        public string index(int id , string name)
        {
            return $"id::  {id} name;::{name} ";

        }
        #region example1

        //[HttpGet]
        //public ContentResult GetMovie (int? id, string name)
        //{
        //    //ContentResult result=new ContentResult();
        //    //result.Content = $"Movie:: {id},{name} ";
        //    //result.StatusCode = 700 ;
        //    //return result;
        //    //return Content ($"Movie:: {id},{name} ")

        //}
        #endregion

        [HttpGet]
        public IActionResult GetMovie(int? id ,string name) 
        {
            if (id == 0) return BadRequest();
            else if (id <10) return NotFound();
            else return Content( $"Movie :: {id} , {name}");
        }

        [HttpGet]
        public IActionResult TestRedirectToAction()
        {
            //return Redirect("https://www.youtube.com/");
            //return RedirectToAction("GetMovie");
            return RedirectToAction(nameof(GetMovie), "Movies", new {id = 15, name = "test"});

        }

        [HttpPost]
        public IActionResult TestModelBinding(int? id, string name)
        {
            return Content($"hello {name} your id is {id}");

        }

    }
}
