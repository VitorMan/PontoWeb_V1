using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PontoWeb.Data;
using PontoWeb.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
        

namespace PontoWeb.Controllers
{
    public class FuncionariosController : Controller
    {
        private readonly AppDbContext _context;

        public FuncionariosController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Funcionarios
        public async Task<IActionResult> Index()
        {
            var appDbContext = _context.Funcionarios.Include(f => f.Cargo).Include(f => f.Departamento).Include(f => f.Empresa).Include(f => f.Horario);
            return View(await appDbContext.ToListAsync());
        }

       public async Task<IActionResult> popup()
        {

            return PartialView("");
        }

        // GET: Funcionarios/Create
        public IActionResult Create()
        {
            ViewBag.Cargos = new SelectList(_context.Cargo, "Id", "Descricao");
            ViewBag.Departamentos = new SelectList(_context.Departamento, "Id", "Descricao");
            ViewBag.Empresas = new SelectList(_context.Empresas, "Id", "NomeFantasia");
            ViewBag.Horarios = new SelectList(FiltrarHorarios_Numero_ToList(), "Id", "Descricao");
            return View();
        }

        // POST: Funcionarios/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Nome,Cpf,Pis,DataAdmissao,DataDemissao,Matricula,Email,Ativo,CargoId,DepartamentoId,EmpresaId,HorarioId,DataNascimento")] FuncionariosModel funcionariosModel)
        {
            

            funcionariosModel.DataAdmissao = DateTime.SpecifyKind(funcionariosModel.DataAdmissao, DateTimeKind.Utc);
            funcionariosModel.DataDemissao = DateTime.SpecifyKind(funcionariosModel.DataDemissao, DateTimeKind.Utc);
            funcionariosModel.DataNascimento = DateTime.SpecifyKind(funcionariosModel.DataNascimento, DateTimeKind.Utc);
            _context.Add(funcionariosModel);
            await _context.SaveChangesAsync();
            
            //    return RedirectToAction(nameof(Index));
            ViewBag.Cargos = new SelectList(_context.Cargo, "Id", "Descricao", funcionariosModel.CargoId);
            ViewBag.Departamentos = new SelectList(_context.Departamento, "Id", "Descricao", funcionariosModel.DepartamentoId);
            ViewBag.Empresas = new SelectList(_context.Empresas, "Id", "NomeFantasia", funcionariosModel.EmpresaId);
            ViewBag.Horarios = new SelectList(FiltrarHorarios_Numero_ToList(), "Id", "Descricao", funcionariosModel.HorarioId);
            return View(funcionariosModel);
        }

        private List<PontoWeb.Models.HorariosModel> FiltrarHorarios_Numero_ToList()
        {
            List<HorariosModel> horariosList = _context.Horarios.ToList();
            List<HorariosModel> filtrado = new List<HorariosModel>(horariosList.Count);
            int count = 0;
            var controle = default(HorariosModel);

            foreach (var row in horariosList)
            {
                if (count > 0)
                {
                    if (filtrado.FirstOrDefault(n => n.Numero == row.Numero) == controle)
                    {
                        filtrado.Add(row);
                    }
                }

                count++;
            }
            return(filtrado);
        }


        [HttpPost]
        public IActionResult CreateAjaxCargo([FromBody] CargoModel cargo)
        {
            _context.Cargo.Add(cargo);
            _context.SaveChanges();

            return Json(new
            {
                id = cargo.Id,
                descricao = cargo.Descricao
            });
        }
        public IActionResult CreateAjaxDept([FromBody] DepartamentoModel departamento)
        {
            _context.Departamento.Add(departamento);
            _context.SaveChanges();

            return Json(new
            {
                id = departamento.Id,
                descricao = departamento.Descricao
            });
        }



        // GET: Funcionarios/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var funcionariosModel = _context.Funcionarios.Find(id);
            if (funcionariosModel == null)
            {
                return NotFound();
            }
            ViewBag.CargoId = new SelectList(_context.Cargo, "Id", "Descricao", funcionariosModel.CargoId);
            ViewBag.DepartamentoId = new SelectList(_context.Departamento, "Id", "Descricao", funcionariosModel.DepartamentoId);
            ViewBag.EmpresaId = new SelectList(_context.Empresas, "Id", "NomeFantasia", funcionariosModel.EmpresaId);
            ViewBag.HorarioId = new SelectList(FiltrarHorarios_Numero_ToList(), "Id", "Descricao", funcionariosModel.HorarioId);
            
            return View(funcionariosModel);
        }

        // POST: Funcionarios/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nome,Cpf,Pis,DataAdmissao,DataDemissao,Matricula,Email,Ativo,CargoId,DepartamentoId,EmpresaId,HorarioId,DataNascimento")] FuncionariosModel funcionariosModel)
        {
            if (id != funcionariosModel.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(funcionariosModel);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!FuncionariosModelExists(funcionariosModel.Id))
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
            //ViewData["Cargo"] = new SelectList(_context.Cargo, "Descricao", "Descricao", funcionariosModel.CargoId);
            //ViewData["Departamento"] = new SelectList(_context.Departamento, "Descricao", "Descricao", funcionariosModel.DepartamentoId);
            //ViewData["Empresa"] = new SelectList(_context.Empresas, "Descricao", "NomeFantasia", funcionariosModel.EmpresaId);
            //ViewData["Horario"] = new SelectList(_context.Horarios, "Descricao", "Descricao", funcionariosModel.HorarioId);
            return View(funcionariosModel);
        }

        // GET: Funcionarios/Delete/5
        //public async Task<IActionResult> Delete(int? id)
        //{
        //    if (id == null)
        //    {
        //        return NotFound();
        //    }

        //    var funcionariosModel = await _context.Funcionarios.FirstOrDefaultAsync(m => m.Id == id);
        //    if (funcionariosModel == null)
        //    {
        //        return NotFound();
        //    }

        //    return View(funcionariosModel);
        //}

        // POST: Funcionarios/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var funcionariosModel = await _context.Funcionarios.FindAsync(id);
            
            if (funcionariosModel != null)
            {
                var batidas = _context.CartaoPonto.Where(i => i.FuncionarioId == id).ToList();
                _context.CartaoPonto.RemoveRange(batidas);

                var registros = _context.Registros.Where(i => i.FuncionarioId == id).ToList();
                _context.Registros.RemoveRange(registros);

                _context.Funcionarios.Remove(funcionariosModel);
            }
            else
            {
                return View(nameof(Index));
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool FuncionariosModelExists(int id)
        {
            return _context.Funcionarios.Any(e => e.Id == id);
        }
    }
}
