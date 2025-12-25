using JC.Manager.Model.SysModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Test.Retirement.Common.CfgHelper;
using Test.Retirement.IServices.AccountManager.Auth;
using Test.Retirement.Model.SysModels;

namespace Test.Retirement.Web.AccountManager.Filter
{
    public class AuthCheck : ActionFilterAttribute
    {
        private bool _isEnable = true;   //标识是否验证
        private string _type;            //验证的权限类型 menu 左侧菜单 btn 按钮或弹出窗口
        private string _pageUrl;         //页面路径 用来判断按钮属于哪个页面

        private IAuthServices _accountService;

        public AuthCheck(bool isEnable, string type = "", string pageUrl = "")
        {
            _isEnable = isEnable;
            _type = type;
            _pageUrl = pageUrl;
        }

        /// <summary>
        /// 开始进入方法的时候
        /// </summary>
        /// <param name="filterContext"></param>
        public async void OnActionExecutionAsync(ActionExecutingContext filterContext)
        {
            if (_isEnable)
            {
                //进入方法的时候 判断是否已经登录 如果没有那么就返回错误
                var _Controller = filterContext.Controller as Controllers.BaseController;
                if (_Controller.GetUserId() == 0)  //判断是否登录
                {
                    filterContext.HttpContext.Response.Redirect("/Login/Index");
                }
            }
            base.OnActionExecuting(filterContext);
        }

        /// <summary>
        /// 正在执行的时候处理
        /// </summary>
        /// <param name="context"></param>
        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            /*
             * 已经登录完成,开始验证是否有权限, 菜单权限 和 按钮权限
             * 如果没有权限返回提示信息 有权限就继续执行
             */
            var accountService = filterContext.HttpContext.RequestServices.GetService(typeof(IAuthServices));
            _accountService = (IAuthServices)accountService;
            var _Controller = filterContext.Controller as Controllers.BaseController;
            if (_isEnable)
            {
                var UserID = _Controller.GetUserId();
                var RoleID = _Controller.GetRoleId();
                if (_Controller.GetUserId() != 0)  //判断是否登录
                {
                    //需要进行权限验证, 判断菜单和按钮
                    switch (_type.ToLower())
                    {
                        case "menu":
                            var route = filterContext.RouteData.Values;
                            //验证菜单权限
                            var link = string.Format("/{0}/{1}", route["controller"], route["action"]);
                            var res = _accountService.GetPermissionsMenuID(UserID, RoleID, link);
                            if (!string.IsNullOrWhiteSpace(res.Result))
                            {
                                var strButton = _accountService.GetButtonHtml(UserID, res.Result.ToLong(), RoleID);
                                //返回新增按钮
                                _Controller.ViewBag.toolbar = strButton.Result.Item1;
                                _Controller.ViewBag.tools = strButton.Result.Item2;
                            }
                            else
                            {
                                MessageResult ajaxResult = new MessageResult()
                                {
                                    Succeed = false,
                                    msg = "您没有访问此功能的权限，请联系管理员！"
                                };
                                filterContext.Result = new JsonResult(ajaxResult);
                            }
                            break;
                        case "button":
                            //验证按钮权限
                            #region 验证按钮权限

                            string action = filterContext.RouteData.Values["Action"].ToString();
                            var id = filterContext.RouteData.Values["id"];  //如果存在id是编辑，否则是添加
                            if (action == "Edit" && (id == null || id.ToString() == "0"))
                            {
                                action = "Add";
                            }
                            //bool b = await _accountService.IsButtonPower(_Controller.GetUserId(), _pageUrl, action);
                            bool b = true;
                            if (!b)
                            {
                                //filterContext.Result = new ContentResult() { Content = "<strong>您没有访问此功能的权限，请联系管理员！</strong>" };
                                MessageResult ajaxResult = new MessageResult()
                                {
                                    Succeed = false,
                                    msg = "您没有访问此功能的权限，请联系管理员！"
                                };
                                filterContext.Result = new JsonResult(ajaxResult);
                            }

                            #endregion 验证按钮权限
                            break;
                        default:
                            break;
                    }
                }
                else
                {
                    filterContext.HttpContext.Response.Redirect("/login/Index");
                }
            }
        }
    }
}