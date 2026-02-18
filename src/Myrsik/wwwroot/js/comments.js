(function () {
    "use strict";
    var Comments; 

    Comments.defaultOptions = {
        urls: {
            list: '',
            create: '',
            update: '',
            'delete': ''
        },
        buttons: {
            create: '.send-comment',
            edit: '.edit-comment',
            update: '.save-comment',
            'delete': '.delete-comment'
        },
        container: '.comments-container',
        item: '.comment-item',

        template: '#comment-item-template',
        confirmationMessage: 'Are you sure want to delete this comment ?'
    };

    /*
    * Comments constructor
    */
    function Comments(options) {

        this.options = $.extend(Comments.defaultOptions, options);
        this.containerEl = $(this.options.container);
        this.attachHandlers();
    };

    Comments.prototype.attachHandlers = function ()
    {
        this.containerEl.on('click', this.options.buttons.edit, $.proxy(this.editComment, this));
        this.containerEl.on('click', this.options.buttons.delete, $.proxy(this.deleteComment, this));
        this.containerEl.on('click', this.options.buttons.update, $.proxy(this.saveComment, this));
        $(this.options.buttons.create).click($.proxy(this.createComment, this));

        this.containerEl.on('mouseenter', this.options.item, function (e) {
            $(this).find('.comment-actions').show();
        });
        this.containerEl.on('mouseleave', this.options.item, function (e) {
            $(this).find('.comment-actions').hide();
        });
    };


    Comments.prototype.changeButtonsVisibility = function (parent, mode) {
        if (mode) {
            parent.find(this.options.buttons.edit).hide();
            parent.find(this.options.buttons.delete).hide();
            parent.find(this.options.buttons.update).show();
        } else {
            parent.find(this.options.buttons.edit).show();
            parent.find(this.options.buttons.delete).show();
            parent.find(this.options.buttons.update).hide();
        }
    };


    Comments.prototype.editComment = function (e) {
        e.originalEvent.preventDefault();
        var parent = $(e.currentTarget).closest(this.options.item);
        this.changeButtonsVisibility(parent, true);

        var el = parent.find('.comment-content');
        el.html($('<textarea class="materialize-textarea"></textarea>').val(el.html()));
        el.find('textarea').focus();
    };


    Comments.prototype.deleteComment = function (e) {
        e.originalEvent.preventDefault();

        var parent = $(e.currentTarget).closest(this.options.item);
        var id = parent.data('id');

        if (!confirm(this.options.confirmationMessage)) return;

        $.ajax({
            url: this.options.urls.delete,
            method: 'POST',
            data: { id: id },
            success: function (response) {
                if (response.success) {
                    parent.remove();
                } else {
                    alert(response.Message);
                }
            }
        });
    };

    Comments.prototype.saveComment = function (e) {
        e.originalEvent.preventDefault();

        var parent = $(e.currentTarget).closest(this.options.item);
        var comment = parent.find('.comment-content textarea').val();
        var id = parent.data('id');

        var self = this;

        $.ajax({
            url: this.options.urls.update,
            method: 'POST',
            data: { orderId: this.containerEl.data('orderid'), id: id, comment: comment },
            success: function (response) {
                if (response.success) {
                    var html = self.renderComment(response.data);
                    parent.after(html);
                    parent.remove();

                    self.changeButtonsVisibility(parent);

                } else {
                    alert(response.Message);
                }
            }
        });
    };

    Comments.prototype.createComment = function (e) {
        e.originalEvent.preventDefault();

        var parent = $(e.currentTarget).closest(this.options.item);
        var comment = parent.find('.comment-content textarea').val();
        var id = parent.data('id');

        var self = this;

        var comment = $('#Comment').val();
        if (!comment) return;

        $.ajax({
            url: this.options.urls.create,
            method: 'POST',
            data: { orderId: this.containerEl.data('orderid'), comment: comment },
            success: function (response) {
                if (response.success) {
                    var html = self.renderComment(response.data);
                    self.containerEl.prepend(html);
                    $('#Comment').val('');

                } else {
                    alert(response.Message);
                }
            }
        });
    };

    Comments.prototype.loadList = function (callback) {
        var self = this;

        $.ajax({
            url: this.options.urls.list,
            method: 'GET',
            data: { orderId: this.containerEl.data('orderid') },
            success: function (response) {
                if (response.rows) {
                    self.containerEl.html('');
                    $('#Comment').val('');
                    for (var i = 0; i < response.rows.length; i++) {
                        var html = self.renderComment(response.rows[i]);
                        self.containerEl.append(html);
                    }

                    if (typeof (callback) === "function") {
                        callback();
                    }

                } else {
                    alert(response.Message);
                }
            }
        });
    };

    Comments.prototype.renderComment = function (comment) {
        var tmpl = $.templates(this.options.template);
        var html = tmpl.render(comment);
        return html;
    };

    window.Comments = Comments;
})();