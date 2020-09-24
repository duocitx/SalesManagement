using DSoft.Modules;
using DSoft.Web.Mvc;
using DSoft.Web.Security;
using Modules.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Modules.Controllers
{
    [DefaultAuthorize(Users = "system")]
    public class ApiController : AdminController
    {
        private class CodeComparer : IEqualityComparer<string>
        {
            public bool Equals(string x, string y)
            {
                if (string.IsNullOrWhiteSpace(x))
                {
                    return string.IsNullOrWhiteSpace(y);
                }
                return x.ToLower() == y.ToLower();
            }

            public int GetHashCode(string obj)
            {
                if (obj == null)
                {
                    return 0;
                }
                return obj.ToLower().GetHashCode();
            }
        }

        public JsonResult List()
        {
            var model = ModuleManager.Modules.GroupBy(x => x.Category).Select(g => new
            {
                Group = g.Key,
                Items = g.OrderBy(x => x.Weight).ToList()
            });

            List<GroupModel> groups = new List<GroupModel>();
            foreach (var g in model)
            {
                GroupModel group = new GroupModel
                {
                    Title = g.Group,
                    Modules = new List<ModuleModel>()
                };
                foreach (var item in g.Items)
                {
                    ModuleModel module = new ModuleModel
                    {
                        Code = item.Code,
                        Name = item.Name,
                        Description = item.Description,
                        Enabled = !item.Disabled,
                        Dependencies = ModuleManager.Modules.Where(x => item.Dependencies.Contains(x.Code, new CodeComparer())).Select(x => new ModuleDpendency
                        {
                            Name = x.Name,
                            Enabled = !x.Disabled
                        }).ToArray(),
                        System = item.System,
                        Version = item.Version.ToString(),
                        RequiredBy = ModuleManager.Modules.Where(x => x.Dependencies.Contains(item.Code, new CodeComparer())).Select(x => new ModuleDpendency
                        {
                            Name = x.Name,
                            Enabled = !x.Disabled
                        }).ToArray()
                    };
                    group.Modules.Add(module);
                }
                groups.Add(group);
            }

            return Json(groups, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public JsonResult Update(string module)
        {
            ModuleManager.Update(module);
            return Json(true);
        }

        [HttpPost]
        public JsonResult Refresh()
        {
            ModuleManager.Refresh();
            return Json(true);
        }

        [HttpPost]
        public JsonResult Install(HttpPostedFile file)
        {
            //if(file.t)
            return Json(true);
        }

        [HttpPost]
        public JsonResult Uninstall(string module)
        {
            ModuleManager.Uninstall(module);
            return Json(true);
        }

        [HttpPost]
        public JsonResult Change(string module, bool enabled)
        {
            if (enabled)
            {
                ModuleManager.Enable(module);
            }
            else
            {
                ModuleManager.Disable(module);
            }
            return Json(true);
        }
    }
}
