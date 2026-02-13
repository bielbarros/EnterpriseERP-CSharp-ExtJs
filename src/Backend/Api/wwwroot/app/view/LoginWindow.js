Ext.namespace('App.view');

App.view.LoginWindow = Ext.extend(Ext.Window, {
    title: 'Login',
    width: 360,
    modal: true,
    closable: false,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 80,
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
                    var vals = this.form.getForm().getValues();
                    App.auth.login({ email: vals.email, password: vals.password }, function(ok, data){
                        if (ok){
                            me.close();
                            new App.view.MainViewport().render(document.body);
                            App.toast.success('Bem vindo');
                        } else {
                            App.toast.error('Credenciais inválidas');
                        }
                    });
                }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.LoginWindow.superclass.initComponent.apply(this, arguments);
    }
});

