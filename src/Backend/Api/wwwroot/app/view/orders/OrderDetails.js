Ext.namespace('App.view.orders');

App.view.orders.OrderDetails = Ext.extend(Ext.Window, {
    title: 'Detalhes do Pedido',
    width: 700,
    height: 400,
    modal: true,
    initComponent: function(){
        var me = this;
        this.orderId = this.orderId || null;
        this.bodyPanel = new Ext.Panel({ bodyStyle: 'padding:10px' , autoScroll:true, html: 'Carregando...' });
        Ext.apply(this, { items: [ this.bodyPanel ], buttons: [
            { text: 'Confirmar', handler: function(){ if (!me.orderId) return; App.api.request({ url: '/Orders/' + me.orderId + '/confirm', method: 'POST', success: function(){ App.toast.success('Pedido confirmado'); me.fireEvent('updated'); me.close(); }, failure: function(){ App.toast.error('Falha ao confirmar'); } }); } },
            { text: 'Cancelar Pedido', handler: function(){ if (!me.orderId) return; App.api.request({ url: '/Orders/' + me.orderId + '/cancel', method: 'POST', success: function(){ App.toast.success('Pedido cancelado'); me.fireEvent('updated'); me.close(); }, failure: function(){ App.toast.error('Falha ao cancelar'); } }); } },
            { text: 'Fechar', handler: function(){ me.close(); } }
        ]});
        App.view.orders.OrderDetails.superclass.initComponent.apply(this, arguments);
        this.on('show', this.loadDetails, this);
    },
    loadDetails: function(){
        var me = this;
        if (!this.orderId) { this.bodyPanel.update('Pedido inválido'); return; }
        App.api.request({
            url: '/Orders/' + this.orderId,
            method: 'GET',
            success: function(resp){
                try {
                    var obj = Ext.decode(resp.responseText || '{}');
                    var html = '<h3>Pedido ' + (obj.orderNumber || obj.OrderNumber || '') + '</h3>';
                    html += '<p><b>Cliente:</b> ' + (obj.clientName || obj.ClientName || '') + '</p>';
                    html += '<p><b>Total:</b> ' + (Ext.util.Format ? Ext.util.Format.usMoney(obj.totalAmount || obj.TotalAmount || 0) : obj.totalAmount) + '</p>';
                    html += '<p><b>Status:</b> ' + (obj.status || obj.Status || '') + '</p>';
                    html += '<pre>' + (obj.notes || obj.Notes || '') + '</pre>';
                    me.bodyPanel.update(html);
                } catch(e){ me.bodyPanel.update('Erro ao exibir detalhes'); }
            },
            failure: function(){ me.bodyPanel.update('Falha ao carregar pedido'); }
        });
    }
});

