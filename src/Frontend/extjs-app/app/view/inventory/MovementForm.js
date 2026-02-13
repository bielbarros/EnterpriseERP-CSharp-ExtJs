Ext.namespace('App.view.inventory');

App.view.inventory.MovementForm = Ext.extend(Ext.Window, {
    title: 'Novo Movimento de Estoque',
    width: 560,
    modal: true,
    initComponent: function(){
        var me = this;
        var tenantId = '';
        this.productStore = new App.store.ProductsStore({ tenantId: tenantId });
        this.companyStore = new App.store.CompaniesStore({ tenantId: tenantId });
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 140,
            items: [{
                xtype: 'combo', fieldLabel: 'Produto', name: 'ProductId', store: this.productStore, displayField: 'Name', valueField: 'Id', mode: 'remote', triggerAction: 'all', allowBlank:false, width: 360
            },{
                xtype: 'combo', fieldLabel: 'Empresa', name: 'CompanyId', store: this.companyStore, displayField: 'Name', valueField: 'Id', mode: 'remote', triggerAction: 'all', allowBlank:false, width: 360
            },{
                xtype: 'combo', fieldLabel: 'Tipo', name: 'Type', store: new Ext.data.ArrayStore({fields:['v'],data:[['Entry'],['Exit'],['Adjustment']]}), displayField: 'v', valueField: 'v', allowBlank:false, width: 200
            },{
                xtype: 'numberfield', fieldLabel: 'Quantidade', name: 'Quantity', decimalPrecision:4, allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Referência', name: 'Reference'
            },{
                xtype: 'textarea', fieldLabel: 'Observação', name: 'Note', width: 360, height: 80
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    // normalize quantity sign for Exit
                    vals.Quantity = parseFloat(vals.Quantity);
                    App.api.request({
                        url: '/Stock/movements',
                        method: 'POST',
                        jsonData: vals,
                        success: function(){ App.toast.success('Movimento registrado.'); me.fireEvent('saved'); me.close(); },
                        failure: function(){ App.toast.error('Falha ao registrar movimento.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.inventory.MovementForm.superclass.initComponent.apply(this, arguments);
    }
});

