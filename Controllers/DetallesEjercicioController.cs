using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FrontProyectoFit.Controllers
{
    public class DetallesEjercicioController : Controller
    {
        // GET: DetallesEjercicio
        public ActionResult Index()
        {
            return View();
        }

        // GET: DetallesEjercicio/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: DetallesEjercicio/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: DetallesEjercicio/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: DetallesEjercicio/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: DetallesEjercicio/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: DetallesEjercicio/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: DetallesEjercicio/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}
