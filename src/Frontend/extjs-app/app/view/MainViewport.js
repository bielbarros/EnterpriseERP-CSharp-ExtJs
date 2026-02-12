Ext.namespace('App.view');

App.view.MainViewport = Ext.extend(Ext.Panel, {
    layout: 'fit',
    initComponent: function(){
        this.items = [{
            xtype: 'panel',
            title: 'Kripton ERP',
            html: '<div id="main-content"></div>'
        }];
        App.view.MainViewport.superclass.initComponent.apply(this, arguments);
        // render products grid into panel
        this.on('render', function(){
            var grid = new App.view.products.ProductsGrid();
            grid.render('main-content');
        }, this);
    }
});

