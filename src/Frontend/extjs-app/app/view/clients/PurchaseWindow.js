Ext.namespace('App.view.clients');

App.view.clients.PurchaseWindow = Ext.extend(Ext.Window, {
    title: 'Adicionar Compra',
    width: 400,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'numberfield', fieldLabel: 'Valor', name: 'Amount', decimalPrecision:2, allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Descrição', name: 'Description'
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    Ext.Ajax.request({
                        url: App.api.baseUrl + '/Clients/' + me.clientId + '/purchases',
                        method: 'POST',
                        headers: { 'Authorization': 'Bearer ' + (App.auth.getAccessToken() || '') },
                        jsonData: vals,
                        success: function(){ me.fireEvent('saved'); me.close(); },
                        failure: function(){ App.toast.error('Erro ao registrar compra.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.clients.PurchaseWindow.superclass.initComponent.apply(this, arguments);
    }
});

