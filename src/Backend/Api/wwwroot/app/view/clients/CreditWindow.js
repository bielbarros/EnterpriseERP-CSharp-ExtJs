Ext.namespace('App.view.clients');

App.view.clients.CreditWindow = Ext.extend(Ext.Window, {
    title: 'Resumo de Crédito',
    width: 500,
    height: 300,
    modal: true,
    initComponent: function(){
        var me = this;
        this.html = '<div id="credit-summary"></div>';
        Ext.apply(this, { items: [{ xtype: 'box', autoEl: { tag: 'div', id: 'credit-summary' } }] });
        App.view.clients.CreditWindow.superclass.initComponent.apply(this, arguments);
        this.on('render', function(){
            Ext.Ajax.request({
                url: App.api.baseUrl + '/Clients/' + me.clientId + '/credit',
                method: 'GET',
                headers: { 'Authorization': 'Bearer ' + (App.auth.getAccessToken() || '') },
                success: function(resp){
                    var data = Ext.decode(resp.responseText || '{}');
                    var html = '<ul>';
                    html += '<li>Limite: ' + Ext.util.Format.usMoney(data.creditLimit || 0) + '</li>';
                    html += '<li>Saldo Devedor: ' + Ext.util.Format.usMoney(data.outstanding || 0) + '</li>';
                    html += '<li>Disponível: ' + Ext.util.Format.usMoney((data.creditLimit || 0) - (data.outstanding || 0)) + '</li>';
                    html += '</ul>';
                    Ext.get('credit-summary').update(html);
                },
                failure: function(){ Ext.get('credit-summary').update('Erro ao obter resumo de crédito.'); }
            });
        }, this);
    }
});

