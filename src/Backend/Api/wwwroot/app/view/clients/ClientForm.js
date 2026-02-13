Ext.namespace('App.view.clients');

App.view.clients.ClientForm = Ext.extend(Ext.Window, {
    title: 'Cliente',
    width: 620,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 160,
            items: [{
                xtype: 'textfield', fieldLabel: 'Nome', name: 'Name', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'CPF/CNPJ', name: 'CpfCnpj', allowBlank:false
            },{
                xtype: 'textfield', fieldLabel: 'Inscrição Estadual', name: 'InscricaoEstadual'
            },{
                xtype: 'textfield', fieldLabel: 'Estado (UF)', name: 'State'
            },{
                xtype: 'numberfield', fieldLabel: 'Limite de Crédito', name: 'CreditLimit', decimalPrecision:2, value:0
            },{
                xtype: 'checkbox', fieldLabel: 'Pessoa Jurídica', name: 'IsLegalPerson', checked: false
            }],
            buttons: [{
                text: 'Salvar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    vals.CreditLimit = parseFloat(vals.CreditLimit || 0);
                    var isEdit = !!me.record;
                    var url = isEdit ? '/Clients/' + me.record.get('Id') : '/Clients';
                    var method = isEdit ? 'PUT' : 'POST';
                    App.api.request({
                        url: url,
                        method: method,
                        jsonData: vals,
                        success: function(resp){
                            App.toast.success('Cliente salvo.');
                            me.fireEvent('saved');
                            me.close();
                        },
                        failure: function(){ App.toast.error('Erro ao salvar cliente.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.clients.ClientForm.superclass.initComponent.apply(this, arguments);
        if (this.record) this.form.getForm().loadRecord(this.record);
    }
});

