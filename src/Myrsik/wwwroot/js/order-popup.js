$(function () {
    var modal = $('#order-modal').modal({
        complete: function () {
            $('input[name="ProductId"]').val('');
        }
    });
    $('.btn-order').click(function (e) {
        e.preventDefault();
        e.stopPropagation();

        var productId = $(this).closest('[data-id]').data('id');
        var available = $(this).closest('[data-status]').data('status');
        $('input[name="ProductId"]').val(productId); 
        if (available) {
            $('#order-modal .modal-subheader:eq(0)').show();
            $('#order-modal .modal-subheader:eq(1)').hide();
        } else {
            $('#order-modal .modal-subheader:eq(0)').hide(); 
            $('#order-modal .modal-subheader:eq(1)').show();
        }
        grecaptcha.reset(0);
        
        var reCaptchaWidth = 304;
        var containerWidth = $('.container').width();
        var inputWidth = document.body.clientWidth * 0.8 - 24 * 2;

        if (document.body.clientWidth < 600 && inputWidth < reCaptchaWidth) {
            var captchaScale = inputWidth / reCaptchaWidth;
            $('.g-recaptcha').css({
                'transform': 'scale(' + captchaScale + ')',
                'transform-origin': 'left top'
            });
        }
        modal.modal('open');
    });

    $('#order-modal .modal-btn-confirm').click(function (e) {
        e.preventDefault();

        var resp = grecaptcha.getResponse(0);
        var keys = ["Name", "Phone", "g-recaptcha-response"];

        var isValid = true;
        for (var indx in keys) {
            var el = $('[name="' + keys[indx] + '"]');
            if (!el.val()) {
                isValid = false;
                el.addClass("invalid");
                el.closest('.input-field').find('.validation-message').show();
            } else {
                el.removeClass("invalid");
                el.closest('.input-field').find('.validation-message').hide();
            }
        }

        if (!isValid)
            return;

        $.ajax({
            url: modal.data('url'),
            method: 'POST',
            data: modal.find('form').serialize(),
            success: function (resp) {
                if (resp.errorCode) {
                    for (var indx in resp.data) {
                        var el = $('[name="' + resp.data[indx] + '"]');
                        el.addClass("invalid");
                        el.closest('.input-field').find('.validation-message').show();
                    }
                    grecaptcha.reset(0);
                    return;
                }
                modal.modal('close');


// Создаем HTML для модала
                var modalHtml = `
<div id="order-confirm-modal" class="modal">
    <div class="modal-content">
        <h5>${resp.message}</h5>
    </div>
    <div class="modal-footer">
        <button class="modal-action modal-close primary-color waves-effect waves-green btn-flat">OK</button>
    </div>
</div>`;

// Добавляем в body
                $('body').append(modalHtml);

// Инициализируем и открываем
                $('#order-confirm-modal').modal({
                    startingTop: '30%'
                });
                $('#order-confirm-modal').modal('open');
            }
        });
    });
});