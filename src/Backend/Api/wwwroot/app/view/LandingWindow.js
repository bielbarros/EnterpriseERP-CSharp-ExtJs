Ext.namespace('App.view');

App.view.LandingWindow = Ext.extend(Ext.Window, {
    title: 'Bem-vindo ao Kripton ERP',
    width: 520,
    height: 230,
    modal: true,
    closable: false,
    autoScroll: true,
    initComponent: function(){
        var me = this;

        this.tab = new Ext.TabPanel({
            activeTab: 0,
            plain: true,
            defaults: { bodyStyle: 'padding:10px' },
            height: 200,
            items: [{
                title: 'Entrar',
                xtype: 'form',
                itemId: 'loginForm',
                labelWidth: 80,
                defaults: { anchor: '100%' },
                items: [{
                    xtype: 'textfield',
                    fieldLabel: 'Email',
                    name: 'email',
                    allowBlank: false
                },{
                    xtype: 'textfield',
                    inputType: 'password',
                    fieldLabel: 'Senha',
                    name: 'password',
                    allowBlank: false
                }],
                buttons: [{
                    text: 'Entrar',
                    scope: this,
                    handler: function(){
                        var form = this.tab.getComponent('loginForm').getForm();
                        if (!form.isValid()) return;
                        var vals = form.getValues();
                        App.auth.login({ email: vals.email, password: vals.password, Device: navigator.userAgent || 'web' }, function(ok, data){
                            if (ok){
                                console.log('[Auth] login success, creating MainViewport');
                                me.close();
                                new App.view.MainViewport();
                                App.toast.success('Bem vindo');
                            } else {
                                var msg = (data && data.message) ? data.message : 'Credenciais inválidas';
                                App.toast.error(msg);
                            }
                        });
                    }
                }]
            },{
                title: 'Cadastrar',
                xtype: 'form',
                itemId: 'registerForm',
                labelWidth: 100,
                defaults: { anchor: '100%' },
                items: [{
                    xtype: 'textfield',
                    fieldLabel: 'Nome',
                    name: 'name',
                    allowBlank: false
                },{
                    xtype: 'textfield',
                    fieldLabel: 'Email',
                    name: 'email',
                    allowBlank: false
                },{
                    xtype: 'textfield',
                    inputType: 'password',
                    fieldLabel: 'Senha',
                    name: 'password',
                    allowBlank: false
                },{
                    xtype: 'textfield',
                    inputType: 'password',
                    fieldLabel: 'Confirmar Senha',
                    name: 'confirmPassword',
                    allowBlank: false
                }],
                buttons: [{
                    text: 'Criar Conta',
                    scope: this,
                    handler: function(){
                        var form = this.tab.getComponent('registerForm').getForm();
                        if (!form.isValid()) return;
                        var vals = form.getValues();
                        if (vals.password !== vals.confirmPassword){
                            App.toast.error('As senhas não conferem');
                            return;
                        }
                        // call backend register endpoint (best-effort)
                        App.api.request({
                            url: '/auth/register',
                            method: 'POST',
                            jsonData: { name: vals.name, email: vals.email, password: vals.password },
                            success: function(resp){
                                // Try to auto-login after successful registration
                                App.toast.success('Conta criada com sucesso. Efetuando login...');
                                App.auth.login({ email: vals.email, password: vals.password, Device: navigator.userAgent || 'web' }, function(ok, data){
                                    if (ok){
                                        console.log('[Auth] auto-login success after register, creating MainViewport');
                                        me.close();
                                        new App.view.MainViewport();
                                        App.toast.success('Bem vindo');
                                    } else {
                                        var msg = (data && data.message) ? data.message : 'Conta criada, mas auto-login falhou. Faça login manualmente.';
                                        App.toast.info(msg);
                                        me.tab.setActiveTab(0);
                                    }
                                });
                            },
                            failure: function(resp){
                                var msg = 'Falha ao criar conta ('+resp.status+')';
                                try { var body = Ext.decode(resp.responseText); if (body && body.message) msg = body.message; }catch(e){}
                                App.toast.error(msg);
                            }
                        });
                    }
                }]
            }]
        });

        Ext.apply(this, { items: [ this.tab ] });
        App.view.LandingWindow.superclass.initComponent.apply(this, arguments);
    }
});

