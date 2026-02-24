Ext.namespace('App.view.orders');

App.view.orders.OrderForm = Ext.extend(Ext.Window, {
    title: 'Novo Pedido',
    width: 600,
    modal: true,
    initComponent: function(){
        var me = this;
        // items store for order lines
        this.itemsStore = new Ext.data.SimpleStore({
            fields: ['ProductId','ProductName','Quantity','UnitPrice','Discount','Taxes','LineTotal'],
            data: []
        });

        // grid to display order items
        this.itemsGrid = new Ext.grid.GridPanel({
            title: 'Itens do Pedido',
            height: 220,
            store: this.itemsStore,
            columns: [
                {header: 'Produto', dataIndex: 'ProductName', width: 220},
                {header: 'Quantidade', dataIndex: 'Quantity', width: 80},
                {header: 'Preço Unit.', dataIndex: 'UnitPrice', width: 90, renderer: Ext.util.Format.usMoney},
                {header: 'Desconto', dataIndex: 'Discount', width: 80, renderer: Ext.util.Format.usMoney},
                {header: 'Impostos', dataIndex: 'Taxes', width: 80, renderer: Ext.util.Format.usMoney},
                {header: 'Subtotal', dataIndex: 'LineTotal', width: 100, renderer: Ext.util.Format.usMoney}
            ],
            tbar: [{
                text: 'Adicionar item',
                handler: function(){
                    // simple add-item window
                    var win = new Ext.Window({
                        title: 'Adicionar item',
                        modal: true,
                        width: 420,
                        items: [{
                            xtype: 'form',
                            bodyStyle: 'padding:10px',
                            labelWidth: 110,
                            items: [
                                { xtype: 'combo', fieldLabel: 'Produto', name: 'ProductId', hiddenName: 'ProductId', store: new App.store.ProductsStore({ tenantId: App.auth.getTenantId ? App.auth.getTenantId() : '' }), displayField: 'Name', valueField: 'Id', mode: 'remote', forceSelection: true, triggerAction: 'all', allowBlank:false },
                                { xtype: 'numberfield', fieldLabel: 'Quantidade', name: 'Quantity', value: 1, allowBlank:false, decimalPrecision:3 },
                                { xtype: 'numberfield', fieldLabel: 'Preço Unit.', name: 'UnitPrice', decimalPrecision:2, allowBlank:false },
                                { xtype: 'numberfield', fieldLabel: 'Desconto', name: 'Discount', decimalPrecision:2, value:0 },
                                { xtype: 'numberfield', fieldLabel: 'Impostos', name: 'Taxes', decimalPrecision:2, value:0 }
                            ],
                            buttons: [{
                                text: 'Adicionar',
                                handler: function(btn){
                                    var f = btn.ownerCt.ownerCt.getForm();
                                    if (!f.isValid()) return;
                                    var v = f.getValues();
                                    var prodRec = f.findField('ProductId').store.getById(v.ProductId) || null;
                                    var pname = prodRec ? prodRec.get('Name') : '';
                                    var qty = parseFloat(v.Quantity) || 0;
                                    var up = parseFloat(v.UnitPrice) || 0;
                                    var disc = parseFloat(v.Discount) || 0;
                                    var taxes = parseFloat(v.Taxes) || 0;
                                    var lineTotal = (up * qty) - disc + taxes;
                                    me.itemsStore.add(new Ext.data.Record({ ProductId: v.ProductId, ProductName: pname, Quantity: qty, UnitPrice: up, Discount: disc, Taxes: taxes, LineTotal: lineTotal }));
                                    win.close();
                                    me.updateTotals();
                                }
                            },{
                                text: 'Cancelar',
                                handler: function(){ win.close(); }
                            }]
                        }]
                    });
                    win.show();
                }
            }, {
                text: 'Remover item',
                handler: function(){
                    var sel = me.itemsGrid.getSelectionModel().getSelected();
                    if (!sel) { App.toast.info('Selecione um item'); return; }
                    me.itemsStore.remove(sel);
                    me.updateTotals();
                }
            }]
        });

        // main form (header)
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'textfield', fieldLabel: 'Número do Pedido', name: 'OrderNumber', allowBlank:false
            },{
                xtype: 'combo', fieldLabel: 'Empresa', name: 'CompanyId', hiddenName: 'CompanyId', store: new App.store.CompaniesStore({ tenantId: App.auth.getTenantId ? App.auth.getTenantId() : '' }), displayField: 'Name', valueField: 'Id', mode: 'remote', forceSelection: true, triggerAction: 'all', allowBlank:false
            },{
                xtype: 'combo', fieldLabel: 'Cliente', name: 'ClientId', hiddenName: 'ClientId', store: new App.store.ClientsStore({ tenantId: App.auth.getTenantId ? App.auth.getTenantId() : '' }), displayField: 'Name', valueField: 'Id', mode: 'remote', forceSelection: true, triggerAction: 'all', allowBlank:false
            },{
                xtype: 'datefield', fieldLabel: 'Data', name: 'CreatedAt', value: new Date(), allowBlank:false
            },{
                xtype: 'textarea', fieldLabel: 'Observações', name: 'Notes'
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()){
                        App.toast.error('Preencha os dados do cabeçalho.');
                        return;
                    }
                    if (me.itemsStore.getCount() === 0){
                        App.toast.error('Adicione pelo menos um item.');
                        return;
                    }
                    var vals = me.form.getForm().getValues();
                    // build payload
                    var payload = {
                        TenantId: App.auth && App.auth.getTenantId ? App.auth.getTenantId() : '',
                        CompanyId: vals.CompanyId,
                        ClientId: vals.ClientId,
                        Items: []
                    };
                    me.itemsStore.each(function(r){
                        payload.Items.push({
                            ProductId: r.get('ProductId'),
                            Quantity: parseFloat(r.get('Quantity') || 0),
                            UnitPrice: parseFloat(r.get('UnitPrice') || 0),
                            Discount: parseFloat(r.get('Discount') || 0),
                            Taxes: parseFloat(r.get('Taxes') || 0)
                        });
                    });
                    App.api.request({
                        url: '/Orders',
                        method: 'POST',
                        jsonData: payload,
                        success: function(resp){ App.toast.success('Pedido criado.'); me.fireEvent('saved'); me.close(); },
                        failure: function(){ App.toast.error('Erro ao criar pedido.'); }
                    });
                }
            },{
                text: 'Cancelar',
                handler: function(){ me.close(); }
            }]
        });

        Ext.apply(this, { items: [ this.form, this.itemsGrid ] });
        App.view.orders.OrderForm.superclass.initComponent.apply(this, arguments);
    }
    ,
    updateTotals: function(){
        var total = 0;
        this.itemsStore.each(function(r){ total += parseFloat(r.get('LineTotal') || 0); });
        // show in window title for feedback
        this.setTitle('Novo Pedido — Total: ' + Ext.util.Format.usMoney(total));
    }
});

