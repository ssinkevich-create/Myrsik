$(function () {
    "use strict";

    $('select').material_select();

    window.pickadate = {};
    window.pickadate.DefaultSettings = {

        monthsFull: ['Январь', 'Февраль', 'Март', 'Апрель', 'Май', 'Июнь', 'Июль', 'Август', 'Сентябрь', 'Октябрь', 'Ноябрь', 'Декабрь'],
        weekdaysFull: ['воскресенье', 'понедельник', 'вторник', 'среда', 'четверг', 'пятница', 'суббота'],
        weekdaysShort: ['Вс', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'],

        // Buttons
        today: 'Сегодня',
        clear: 'Очистить',
        close: 'Закрыть',

        // Accessibility labels
        labelMonthNext: 'Следующий месяц',
        labelMonthPrev: 'Предыдущий месяц',
        labelMonthSelect: 'Выберите месяц',
        labelYearSelect: 'Выберите год',

        monthsShort: ['Январь', 'Февраль', 'Март', 'Апрель', 'Май', 'Июнь', 'Июль', 'Август', 'Сентябрь', 'Октябрь', 'Ноябрь', 'Декабрь'],
        weekdaysLetter: ['Вс', 'Пн', 'Вт', 'Ср', 'Чт', 'Пт', 'Сб'],
        selectMonths: true,
        selectYears: 25,
        //editable: true,
        format: 'dd.mm.yyyy',
        
        firstDay: 1,
        onSet: function (context) {
            this.$node.trigger('pickdate:change', context);
        }
    };

    $('.datepicker').pickadate(window.pickadate.DefaultSettings);
});

$.fn.showConfirmation = function (options) {
    options = options || {};
    return this.each(function () {
        var elem = $(this);
        elem.find('.modal-btn-confirm').on('click', options.okCallback || function () { });

        var modal = elem.modal();
        modal.modal('open');
    });
};

$.fn.shorten = function (settings) {

    var config = {
        ellipsesText: "...",
        moreText: "more",
        lessText: "less"
    };

    if (settings) {
        $.extend(config, settings);
    }

    $(document).off("click", '.morelink');

    $(document).on({
        click: function () {

            var $this = $(this);
            if ($this.hasClass('less')) {
                $this.removeClass('less');
                $this.html(config.moreText);
            } else {
                $this.addClass('less');
                $this.html(config.lessText);
            }
            $this.parent().prev().toggle();
            $this.prev().toggle();
            return false;
        }
    }, '.morelink');

    return this.each(function () {
        var $this = $(this);
        if ($this.hasClass("shortened")) return;

        $this.addClass("shortened");
        var contentEl = $this.children().length == 1 ? $this.children().first() : $this;
        var content = contentEl.html();

        var lineBreak = content.indexOf('<br>');
        if (lineBreak > 0) {
            var c = content.substr(0, lineBreak);
            var h = content.substr(lineBreak, content.length - c.length);
            var html = c + '<span class="moreellipses">' + config.ellipsesText + ' </span><span class="morecontent"><span>' + h + '</span> <a href="#" class="morelink">' + config.moreText + '</a></span>';
            contentEl.html(html);
            $(".morecontent span").hide();
        }
    });

};