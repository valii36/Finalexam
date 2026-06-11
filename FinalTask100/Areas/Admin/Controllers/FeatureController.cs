using FinalTask100.Data;
using FinalTask100.Models;
using FinalTask100.ViewModel.Feaature;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace FinalTask100.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class FeatureController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;


        public FeatureController(AppDbContext context,
                                 IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        public async Task<IActionResult> Index()
        {
            var feature = await _context.Features.ToListAsync();
            return View(feature);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateFeatureVM model)
        {
            if (!ModelState.IsValid) return View(model);
            Feature feature = new Feature
            {
                Title = model.Title,
                Description = model.Description,
                About = model.About
            };

            if (model.Image != null)
            {
                var file = model.Image;
                var fileName = Guid.NewGuid().ToString() + "_" + model.Image.FileName;
                var path = Path.Combine(_env.WebRootPath, "assets", "img", fileName);

                using FileStream stream = new(path, FileMode.Create);

                await file.CopyToAsync(stream);

                feature.Image = fileName;
            }
            await _context.Features.AddAsync(feature);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Detail(int? id)
        {
            if (id is null) return BadRequest();
            var feature = await _context.Features.FindAsync(id.Value);
            if (feature is null) return NotFound();
            return View(feature);
        }
        [HttpPost]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null) return BadRequest();
            var feature = await _context.Features.FindAsync(id.Value);
            if (feature is null) return NotFound();

            _context.Features.Remove(feature);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null) return BadRequest();
            var feature = await _context.Features.FindAsync(id.Value);
            if (feature is null) return NotFound();

            UpdateFeatureVM model = new UpdateFeatureVM
            {
                Description = feature.Description,
                Title = feature.Title,
                About = feature.About,
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id,UpdateFeatureVM model)
        {
            if (id is null) return BadRequest();
            var feature = await _context.Features.FindAsync(id.Value);
            if (feature is null) return NotFound();

            if(!ModelState.IsValid)
                return View(model);
            if (model.Image != null)
            {
                var file = model.Image;
                var fileName = Guid.NewGuid().ToString() + "_" + model.Image.FileName;
                var path = Path.Combine(_env.WebRootPath, "assets", "img", fileName);

                using FileStream stream = new(path, FileMode.Create);

                await file.CopyToAsync(stream);

                feature.Image = fileName;
            }
            feature.Title = model.Title;
            feature.About = model.About;
            feature.Description = model.Description;

            
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");

        }
        




    }
}
