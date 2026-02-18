(function (window, document, undefined) {

    var factory = function ($, DataTable) {
        "use strict";

        //https://datatables.net/reference/option/language.info
        /* Set the defaults for DataTables initialisation */
        $.extend(true, DataTable.defaults, {

            //dom: 'l<"custom-filters">frtip',
            autoWidth: false,
            searching: true,
            ordering: true,
            renderer: 'materialize',
            serverSide: true,
            processing: false,
            lengthChange: true,
            filter: true,
            info: true,
            language: {
                lengthMenu: "Показывать _MENU_ ",
                search: 'Поиск',
                infoFiltered: '(отфильтрованы с _MAX_ записей)',
                info: 'Показаны записи с _START_ по _END_  (всего: _TOTAL_ записей)',
            },
            ajax: {
                dataSrc: 'rows',
                data: function (gridData) {
                    var sortBy = gridData.columns[gridData.order[0].column].data;
                    if (typeof sortBy === "object") { sortBy = sortBy.sort; }
                    
                    var sortDir = gridData.order[0].dir;

                    var search = gridData.search.value;
                    var data = [];

                    var param = function (name, value) {
                        data.push({ 'name': name, 'value': value });
                    };

                    param('page', Math.ceil(gridData.start / gridData.length) + 1);
                    param('pageSize', gridData.length);
                    param('sortBy', sortBy);
                    param('sortDir', sortDir);
                    if (search)
                        param('search', search);
                    param('draw', gridData.draw);
                    if (gridData.hasOwnProperty('filters')) {
                        for (var key in gridData.filters) {
                            param(key, gridData.filters[key]);
                        }
                    }
                    return data;
                },
                beforeSend: function () { $('.dataTables_loading').show(); },
                complete: function () { $('.dataTables_loading').hide(); }
            },

        });


        /* Default class modification */
        $.extend(DataTable.ext.classes, {
            sWrapper: "dataTables_wrapper",
            sFilterInput: "input-field",
            sLengthSelect: "browser-default"
        });


        /* Materialize paging button renderer */
        DataTable.ext.renderer.pageButton.materialize = function (settings, host, idx, buttons, page, pages) {

            var api = new DataTable.Api(settings);
            var classes = settings.oClasses;
            var lang = settings.oLanguage.oPaginate;
            var btnDisplay, btnClass;

            var attach = function (container, buttons) {
                var i, ien, node, button;
                var clickHandler = function (e) {
                    e.preventDefault();
                    if (e.data.action !== 'ellipsis') {
                        api.page(e.data.action).draw(false);
                    }
                };

                for (i = 0, ien = buttons.length ; i < ien ; i++) {
                    button = buttons[i];

                    if ($.isArray(button)) {
                        attach(container, button);
                    }
                    else {
                        btnDisplay = '';
                        btnClass = '';

                        switch (button) {
                            case 'ellipsis':
                                btnDisplay = '&hellip;';
                                btnClass = 'disabled';
                                break;

                            case 'first':
                                btnDisplay = lang.sFirst;
                                btnClass = button + (page > 0 ?
                                    '' : ' disabled');
                                break;

                            case 'previous':
                                btnDisplay = '<i class="material-icons">chevron_left</i>';
                                btnClass = button + (page > 0 ?
                                    '' : ' disabled');
                                break;

                            case 'next':
                                btnDisplay = '<i class="material-icons">chevron_right</i>';
                                btnClass = button + (page < pages - 1 ?
                                    '' : ' disabled');
                                break;

                            case 'last':
                                btnDisplay = lang.sLast;
                                btnClass = button + (page < pages - 1 ?
                                    '' : ' disabled');
                                break;

                            default:
                                btnDisplay = button + 1;
                                btnClass = page === button ?
                                    'active  blue-grey darken-1' : '';
                                break;
                        }

                        if (btnDisplay) {
                            node = $('<li>', {
                                'class': btnClass || 'waves-effect',
                                'aria-controls': settings.sTableId,
                                'tabindex': settings.iTabIndex,
                                'id': idx === 0 && typeof button === 'string' ?
                                    settings.sTableId + '_' + button :
                                    null
                            }).append($('<a>', {
                                'href': '#'
                            }).html(btnDisplay)).appendTo(container);

                            settings.oApi._fnBindAction(
                                node, { action: button }, clickHandler
                            );
                        }
                    }
                }
            };

            attach(
                $(host).empty().html('<ul class="pagination"/>').children('ul'),
                buttons
            );
        };


        //    /*
        //     * TableTools Bootstrap compatibility
        //     * Required TableTools 2.1+
        //     */
        //if (DataTable.TableTools) {
        //        // Set the classes that TableTools uses to something suitable for Bootstrap
        //$.extend(true, DataTable.TableTools.classes, {
        //            "container": "DTTT btn-group",
        //            "buttons": {
        //                "normal": "btn btn-default",
        //                "disabled": "disabled"
        //            },
        //"collection": {
        //    "container": "DTTT_dropdown dropdown-menu",
        //    "buttons": {
        //        "normal": "",
        //        "disabled": "disabled"
        //    }
        //},
        //            "print": {
        //                "info": "DTTT_print_info modal"
        //            },
        //    "select": {
        //        "row": "active"
        //    }
        //});

        // Have the collection use a bootstrap compatible drop down
        //$.extend(true, DataTable.TableTools.DEFAULTS.oTags, {
        //    "collection": {
        //        "container": "ul",
        //        "button": "li",
        //        "liner": "a"
        //    }
        //});
        //    }

    }; // /factory


    // Define as an AMD module if possible
    if (typeof define === 'function' && define.amd) {
        define(['jquery', 'datatables'], factory);
    }
    else if (typeof exports === 'object') {
        // Node/CommonJS
        factory(require('jquery'), require('datatables'));
    }
    else if (jQuery) {
        // Otherwise simply initialise as normal, stopping multiple evaluation
        factory(jQuery, jQuery.fn.dataTable);
    }


})(window, document);