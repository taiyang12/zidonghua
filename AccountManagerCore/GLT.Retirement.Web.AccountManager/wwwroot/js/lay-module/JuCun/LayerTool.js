/*/*const layui = require("../../../lib/layui-v2.8.4/layui");*/

/*const layui = require("../../../lib/layui-v2.8.4/layui");*/

layui.define(['layer', 'jquery'], function (exports) {
    var layer = layui.layer,
        $ = layui.jquery;

    var obj = {
        //打开子页面
        OpenChildrenPage: function (setting, callback) {
            var defaults = {
                type: 2,
                title: setting.title,
                shadeClose: false,
                shade: 0.2,
                area: setting.area || ['50%', '50%'],
                content: setting.content,
                skin: 'layui-layer-molv', //样式类名
                //页面关闭的回调，用于修改 新增后的刷新表格数据
                end() {
                    if (callback) {
                        callback();
                    }
                }
            };
            layer.open(defaults);
        },
        //在子页面中关闭子页面
        CloseChildrenPage: function () {
            var index = parent.layer.getFrameIndex(window.name);
            parent.layer.close(index);
        },
        //成功提示框  icon 1 √  2 x  3 ?   4 锁  5 不开心  6笑脸   7 info   默认7
        ShowSuccessMessage: function (message, isExectCallback, callback, icon) {
            var that = this;
            layer.open({
                title: "温馨提示",
                icon: icon || 7,
                skin: 'layui-layer-molv', //样式类名
                content: message,
                yes: function (index, layero) {
                    layer.close(index); //如果设定了yes回调，需进行手工关闭
                    if (isExectCallback) {
                        if (callback) {
                            callback()
                        } else {
                            try { that.CloseChildrenPage(); } catch { };

                        }
                        //尝试执行刷新操作
                        try {

                            if (parent) {
                                parent.$("[lay-event='search']").click();
                            }
                            else {
                                $("[lay-event='search']").click();
                            }

                        }
                        catch { };
                    }
                }
            });
        },
        ShowConfirmMessage: function (message, isExectYesCallback, yesCallBack, isExectNoCallBack, noCallBack, callBackData, icon) {
            var that = this;
            layer.open({
                title: "温馨提示",
                content: message,
                btn: ['确定', '取消'],
                skin: 'layui-layer-molv', //样式类名
                icon: icon || 3,
                yes: function (index, layero) {
                    layer.close(index);
                    if (isExectYesCallback) {
                        if (yesCallBack) {
                            yesCallBack(callBackData)
                        }
                    }
                },
                btn2: function (index, layero) {
                    layer.close(index);
                    if (isExectNoCallBack) {
                        if (noCallBack) {
                            noCallBack(callBackData)
                        }
                    }
                }
            });

        }
    };

    exports('LayerTool', obj);


})