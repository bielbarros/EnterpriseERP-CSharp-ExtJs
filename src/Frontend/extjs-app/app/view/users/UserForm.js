Ext.namespace('App.view.users');

App.view.users.UserForm = Ext.extend(Ext.Window, {
    title: 'Usuário',
    width: 600,
    modal: true,
    initComponent: function(){
        var me = this;
        this.rolesStore = new Ext.data.JsonStore({ fields: ['name'], proxy: new Ext.data.HttpProxy({ url: '/api/v1/Roles', method: 'GET' }), autoLoad: true });
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'textfield', fieldLabel: 'Email', name: 'Email', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Nome', name: 'Name', allowBlank:false
            },{
                xtype: 'checkbox', fieldLabel: 'Ativo', name: 'IsActive', checked: true
            },{
                xtype: 'multiselect', fieldLabel: 'Roles', name: 'Roles', store: this.rolesStore, displayField: 'name', valueField: 'name', width: 300, height: 80
            },{
                xtype: 'textfield', fieldLabel: 'Nova Senha (opcional)', name: 'NewPassword', inputType: 'password'
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    var isEdit = !!me.record;
                    var url = isEdit ? '/Users/' + me.record.get('Id') : '/Users';
                    var method = isEdit ? 'PUT' : 'POST';
                    // convert Roles if present
                    if (vals.Roles && Ext.isString(vals.Roles)) vals.Roles = vals.Roles.split(',');
                    App.api.request({
                        url: url,
                        method: method,
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Usuário salvo.');
                            me.fireEvent('saved');
                            me.close();
                        },
                        failure: function(){
                            App.toast.error('Erro ao salvar usuário.');
                        }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.users.UserForm.superclass.initComponent.apply(this, arguments);
        if (this.record){
            this.form.getForm().loadRecord(this.record);
        }
    }
});

