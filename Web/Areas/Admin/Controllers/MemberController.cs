using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web.Areas.Admin.Models;
using Web.Models.EF;
using System.Linq.Dynamic.Core;
using Microsoft.AspNetCore.Http.Features;
using DevExpress.Utils.Filtering.Internal;

namespace Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class MemberController : Controller
    {
        private readonly FoodContext _dbContext;
        private Microsoft.AspNetCore.Hosting.IHostingEnvironment _environment;
        public MemberController(FoodContext dbContext, Microsoft.AspNetCore.Hosting.IHostingEnvironment environment)
        {
            _dbContext = dbContext;
        }
        [HttpPost]
        public async Task<IActionResult> getList(jDatatable model)
        {
            var items = (from i in _dbContext.Members select i);
            int recordsTotal = 0;
            if (!string.IsNullOrEmpty(model.columns[model.order[0].column].name) && !string.IsNullOrEmpty(model.order[0].dir))
            {
                items = items.OrderBy(model.columns[model.order[0].column].name + ' ' + model.order[0].dir);
            }
            if (!string.IsNullOrEmpty(model.search.value))
            {
                items = items.Where(i => i.Name.Contains(model.search.value));
            }
            recordsTotal = items.Count();
            var data = await items.Select(i => new
            {
                i.Id,
                i.Name,
                groupName = i.Group.Name,
                i.LastLogin,
                i.Picture
            }).Skip(model.start).Take(model.length).ToListAsync();
            var jsonData = new { draw = model.draw, recordsFiltered = recordsTotal, recordsTotal = recordsTotal, data = data };
            return Ok(jsonData);
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public async Task<IActionResult> getItem(Guid id)
        {
            if (_dbContext.Members == null)
                return NotFound();
            var item = await _dbContext.Members.FindAsync(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }
        [HttpPost]
        public async Task<IActionResult> Save(MemberViewModel model, IFormFile Picture)
        {
            Core.Database.Models.Member item;
            if (model.Id == null)
            {
                item = new Core.Database.Models.Member();
                item.Id = Guid.NewGuid();
                item.CreatedOn = DateTime.Now;
                await _dbContext.Members.AddAsync(item);
            }
            else
            {
                item = await _dbContext.Members.FindAsync(model.Id);
                item.ModifiedOn = DateTime.Now;
            }
            item.Name = model.Name;
            item.LoginName = model.LoginName;
            if (!string.IsNullOrEmpty(model.Password))
            {
                item.Password = model.Password;
            }
            item.Email = model.Email;
            if (Picture != null) 
            {
                var path = Path.Combine(this._environment.WebRootPath, "img/user/", Picture.FileName);
                using (FileStream stream = new FileStream(path, FileMode.Create))
                {
                    await Picture.CopyToAsync(stream);
                    stream.Close();
                }    
                item.Picture = "/img/user/" + Picture.FileName;
            }
            item.GroupId = model.GroupId;
            await _dbContext.SaveChangesAsync();
            return Ok(item);
        }
    }
}
