using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;
using PontoWeb.ViewModels;

namespace PontoWeb.Controllers
{
    public class EmpresasController : Controller
    {
        private readonly AppDbContext _context;

        public EmpresasController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Empresas
        public async Task<ActionResult> Index()
        {
            // 1. Busca os dados brutos do Banco (Models)
            var empresas = _context.Empresas.ToList();

            // 2. Transforma na lista "magra" da ViewModel
#pragma warning disable CS8601 // Possível atribuição de referência nula.
            var listaVM = empresas.Select(e => new EmpresaIndexDadosVM
            {
                Id = e.Id,
                Nome = e.NomeFantasia,
                CNPJ = e.Cnpj, // Ex: "12.345.678/0001-99
                NFolha = e.NFolhaEmpresa,
                Situacao = e.Ativo ? "Ativo" : "Inativo"
            }).ToList();
#pragma warning restore CS8601 // Possível atribuição de referência nula.

            // 3. Monta o objeto final da página
            var viewModel = new EmpresasIndexVM { Empresas = listaVM };

            return View(viewModel);
        }

        // GET: Empresas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empresasModel = await _context.Empresas
                .FirstOrDefaultAsync(m => m.Id == id);
            if (empresasModel == null)
            {
                return NotFound();
            }

            return View(empresasModel);
        }

        // GET: Empresas/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Empresas/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,NomeFantasia,Cnpj,Cpf,Telefone,Email,DataCadastro,Responsavel,CargoResponsavel,EmailResponsavel,NFolhaEmpresa")] EmpresasModel empresasModel)
        {



            if (ModelState.IsValid)
            {
                _context.Add(empresasModel);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            
            return View(empresasModel);
        }

        // GET: Empresas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var empresasModel = await _context.Empresas.FindAsync(id);
            if (empresasModel == null)
            {
                return NotFound();
            }
            return View(empresasModel);
        }

        // POST: Empresas/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomeFantasia,Cnpj,Cpf,Telefone,Email,DataCadastro,Ativo,responsavel,CargoResponsavel,EmailResponsavel,NFolhaEmpresa")] EmpresasModel empresasModel)
        {
            if (id != empresasModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(empresasModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EmpresasModelExists(empresasModel.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(empresasModel);
        }

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(List<int?> id)
        {
            if (id == null)
            {
                Console.WriteLine("\n\n\n ID NOT FOUND \n\n\n");
                return NotFound();
            }
                
                Console.WriteLine("\n\n\n ID  FOUND \n\n\n");
            foreach(var i in id)
            {
                var empresasModel = await _context.Empresas.FindAsync(i);
                if (empresasModel != null)
                {
                    _context.Empresas.Remove(empresasModel);
                }
                await _context.SaveChangesAsync();


            }

            return RedirectToAction(nameof(Index));
        }

        //public async Task<IActionResult> Delete(List<int?> id)
        //{

        //    if (id == null)
        //    {
        //        Console.WriteLine("\n\n\n List de ID NOT FOUND \n\n\n");
        //        return NotFound();
        //    }

        //    Console.WriteLine("\n\n\n List de ID  FOUND \n\n\n");
        //    EmpresasModel? empresasModel = null;
        //    foreach (var i in id)
        //    {
        //        empresasModel = await _context.Empresas.FindAsync(i);
        //        if (empresasModel != null)
        //        {
        //            _context.Empresas.Remove(empresasModel);
        //            await _context.SaveChangesAsync();
        //        }
        //    }


        //    return RedirectToAction(nameof(Index));
        //}

        private bool EmpresasModelExists(int id)
        {
            return _context.Empresas.Any(e => e.Id == id);
        }
    }
}
