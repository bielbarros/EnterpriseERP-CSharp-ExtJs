Ext.namespace('App.view.products');

App.view.products.ChangePriceWindow = Ext.extend(Ext.Window, {
    title: 'Alterar Preço',
    width: 400,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'numberfield', fieldLabel: 'Novo Preço', name: 'NewPrice', decimalPrecision:2, allowBlank:false
            },{
                xtype: 'numberfield', fieldLabel: 'Novo Custo', name: 'NewCost', decimalPrecision:2
            },{
                xtype: 'textarea', fieldLabel: 'Motivo', name: 'Reason'
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    App.api.request({
                        url: '/Products/' + me.productId + '/change-price',
                        method: 'POST',
                        jsonData: vals,
                        success: function(){
                            App.toast.success('Preço alterado e auditado.');
                            me.fireEvent('saved');
                            me.close();
                        },
                        failure: function(){ App.toast.error('Erro ao alterar preço.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.products.ChangePriceWindow.superclass.initComponent.apply(this, arguments);
    }
});

