Ext.namespace('App.view.finance');

App.view.finance.PaymentWindow = Ext.extend(Ext.Window, {
    title: 'Registrar Pagamento',
    width: 420,
    modal: true,
    initComponent: function(){
        var me = this;
        this.form = new Ext.FormPanel({
            bodyStyle: 'padding:10px',
            labelWidth: 140,
            items: [{
                xtype: 'numberfield', fieldLabel: 'Valor', name: 'amount', decimalPrecision:2, allowBlank:false, value: this.remaining || 0
            },{
                xtype: 'datefield', fieldLabel: 'Data de Pagamento', name: 'paymentDate', allowBlank:false, value: new Date()
            }],
            buttons: [{
                text: 'Registrar',
                handler: function(){
                    if (!me.form.getForm().isValid()) return;
                    var vals = me.form.getForm().getValues();
                    App.api.request({
                        url: '/Finance/accounts/' + me.arId + '/pay',
                        method: 'POST',
                        jsonData: { amount: parseFloat(vals.amount), paymentDate: vals.paymentDate },
                        success: function(){ App.toast.success('Pagamento registrado.'); me.fireEvent('paid'); me.close(); },
                        failure: function(resp){ App.toast.error('Erro ao registrar pagamento.'); }
                    });
                }
            },{
                text: 'Cancelar', handler: function(){ me.close(); }
            }]
        });
        Ext.apply(this, { items: [this.form] });
        App.view.finance.PaymentWindow.superclass.initComponent.apply(this, arguments);
    }
});

