Ext.namespace('App.util');

App.util.Toast = function(){}

App.util.Toast.prototype = {
    info: function(msg){
        Ext.Msg.alert('Info', msg);
    },
    error: function(msg){
        Ext.Msg.alert('Erro', msg);
    },
    success: function(msg){
        Ext.Msg.alert('Sucesso', msg);
    }
};

