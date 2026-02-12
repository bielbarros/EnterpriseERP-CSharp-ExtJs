Ext.namespace('App.view.products');

App.view.products.ProductForm = Ext.extend(Ext.Window, {
    title: 'Produto',
    width: 600,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 120,
            items: [{
                xtype: 'textfield', fieldLabel: 'SKU', name: 'SKU', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Código de Barras', name: 'Barcode'
            },{
                xtype: 'textfield', fieldLabel: 'Nome', name: 'Name', allowBlank:false
            },{
                xtype: 'textarea', fieldLabel: 'Descrição', name: 'Description'
            },{
                xtype: 'textfield', fieldLabel: 'Unidade', name: 'UnitOfMeasure', value: 'UN'
            },{
                xtype: 'numberfield', fieldLabel: 'Custo', name: 'Cost', allowBlank:false, decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Preço', name: 'Price', allowBlank:false, decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Margem %', name: 'MarginPercent', decimalPrecision:2
            },{
                xtype: 'numberfield', fieldLabel: 'Estoque Mínimo', name: 'MinStock', decimalPrecision:2
            },{
                xtype: 'checkbox', fieldLabel: 'Controla Estoque', name: 'ControlsStock', checked: true
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    var isEdit = !!me.record;
                    var url = isEdit ? '/Products/' + me.record.get('Id') : '/Products';
                    var method = isEdit ? 'PUT' : 'POST';
                    App.api.request({
                        url: url,
                        method: method,
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Produto salvo.');
                            me.fireEvent('saved');
                            me.close();
                        },
                        failure: function(){
                            App.toast.error('Erro ao salvar produto.');
                        }
                    });
                }
            },{
                text: 'Cancelar',
                handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.products.ProductForm.superclass.initComponent.apply(this, arguments);
        if (this.record){
            this.form.getForm().loadRecord(this.record);
        }
    }
});

