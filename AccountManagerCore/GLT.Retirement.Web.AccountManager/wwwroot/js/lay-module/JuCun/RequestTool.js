/*/*const layui = require("../../../lib/layui-v2.8.4/layui");*/

layui.define(['layer', 'LayerTool'], function (exports) {
    var layer = layui.layer,
        commonTool = layui.LayerTool;
    axios.defaults.headers.post['Content-Type'] = 'application/json' // post请求头的设置
    axios.interceptors.request.use(
        config => {
            return config;
        }, function (error) {
            return Promise.reject(error);
        }
    );

    /**
     * 响应拦截器
     * 每次请求后，判断请求状态码是否正确，及数据做处理
     */
    axios.interceptors.response.use(
        /**
         * 传输层：接口正常或异常，用http状态码
         * 业务层：业务正常或异常，用自定义状态码
         */
        // 请求成功
        res => {
            if (res.status !== 200 && res.status !== 404) {
                return Promise.reject(res)
            }

            // 业务状态码
            let code = res.data.code;
            if (code == 0 || code == 200) {
                // 无code，则请求的是html页面；有code，则返回请求的数据
                return Promise.resolve(res.data)
            }

            errorHandle(code, res.data.msg)
            return Promise.reject(false)
        },
        // 请求失败
        error => {
            const { response } = error
            if (response) {
                // 请求已发出，但是不在2xx的范围 
                errorHandle(response.status, response.data.message)
                return Promise.reject(response)
            } else {
                commonTool.ShowSuccessMessage('网络出现故障,请稍后再试!', false, null, 2);
            }
        }
    )

    /**
    * 请求失败后的错误统一处理
    * @param {Number} status 请求失败的状态码
    */
    const errorHandle = (status, msg) => {
        //alert(msg);
        // 状态码判断
        switch (status) {
            // 2002: 用户名/密码错误
            case 2002:
                commonTool.ShowSuccessMessage('用户名或密码错误!', false, null, 2);
                break
            case -99:
                toLogin();
                break
            case -93:
                toLogin();
                break
            case -97:
                commonTool.ShowSuccessMessage('后台维护中，请稍后再试!', false, null, 2);
                break
            default:
                commonTool.ShowSuccessMessage('后台维护中，请稍后再试,不知道啥错误!', false, null, 2);
            //toLogin();
        }
    }
    /**
     * 跳转登录页
     * 携带当前页面路由，以便在登录完成登录后返回当前页面
     */
    const toLogin = async () => {
        location.replace(RequestConfig.Path.Login.LoginPage);
    }

    var obj = {
        //
        /**
         * Post 请求 callback
         * @param {*} path 请求路径
         * @param {*} data 请求体
         * @param {*} callback 请求成功回调
         * @param {*} btnIdName 按钮ID名称 按钮状态: true 禁用  false 释放
         */
        PostRequest: function (path, data, callBack, btnIdName) {
            const oldText = $('#' + btnIdName).text()
            //禁用按钮 添加提交icon
            $('#' + btnIdName).prop('disabled', true)

            $('#' + btnIdName).html(`<i class="layui-icon layui-icon-loading layui-anim layui-anim-rotate layui-anim-loop"></i> 请求中...`)
            // POST 
            axios.post(path, data).then(response => {
                //释放禁用状态
                if (btnIdName) {
                    $('#' + btnIdName).prop('disabled', false)
                    $('#' + btnIdName).text(oldText)
                }
                if (callBack) {
                    callBack(response);
                }

            }, err => {
                if (btnIdName) {
                    //释放禁用状态
                    $('#' + btnIdName).prop('disabled', false)
                    $('#' + btnIdName).text(oldText)
                }
            });
        },
        // Get 请求
        GetRequest: function (path, callback) {
            axios.get(path).then(response => {
                callback(response);
            });
        },
        /**
        * 同步请求接口
        * @param {*} url 请求地址 
        * @param {*} callBack 回调
        * @param {*} data 请求体
        */
        PostSync(url, callBack, data) {
            let body = {}
            try {
                body = JSON.stringify(data);
            } catch (err) {
                body = {}
            } $.ajax({
                url: url,
                type: 'POST',
                async: false,
                contentType: 'application/json',
                data: body,
                success(res) {
                    callBack(res)
                },
                error() {

                }
            });
        }
    };

    exports('RequestTool', obj);


})