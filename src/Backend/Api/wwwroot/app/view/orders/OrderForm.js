Ext.namespace('App.view.orders');

App.view.orders.OrderForm = Ext.extend(Ext.Window, {
    title: 'Novo Pedido',
    width: 600,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'textfield', fieldLabel: 'Número do Pedido', name: 'OrderNumber', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Cliente', name: 'ClientName', allowBlank:false
            },{
                xtype: 'numberfield', fieldLabel: 'Valor Total', name: 'TotalAmount', decimalPrecision:2, allowBlank:false
            },{
                xtype: 'textarea', fieldLabel: 'Observações', name: 'Notes'
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    vals.TenantId = App.auth && App.auth.getTenantId ? App.auth.getTenantId() : '';
                    App.api.request({
                        url: '/Orders',
                        method: 'POST',
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Pedido criado.');
                            me.fireEvent('saved');
                            me.close();
                        },
                        failure: function(){ App.toast.error('Erro ao criar pedido.'); }
                    });
                }
            },{
                text: 'Cancelar',
                handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.orders.OrderForm.superclass.initComponent.apply(this, arguments);
    }
});

