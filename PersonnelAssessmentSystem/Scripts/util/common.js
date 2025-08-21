/* 入力値をカンマで区切る */
$(function () {
    $(".delimiter-yen").each(function (index, element) {
        element.value = converter.changeNumber2yen(element.value);
    });
    $(".delimiter-yen-element").each(function (index, element) {
        element.innerText = converter.changeNumber2yen(element.innerText);
    });
    $(".delimiter-yen-element-allow-minus").each(function (index, element) {
        if (element.innerText < 0) {
            element.innerText = converter.changeNumber2yen(element.innerText);
            element.innerText = "▲" + element.innerText;
        } else {
            element.innerText = converter.changeNumber2yen(element.innerText);
        };
    });
});
$(function () {
    $(".delimiter-yen").focus(function () {
        $(this).val(converter.changeYen2number($(this).val()));
    }).blur(function () {
        $(this).val(converter.changeNumber2yen($(this).val()));
    });
});

/* モーダル設定 */
$(function () {
    modalConfirmation.setAction(function () { console.log("action") });
    $("#modal-confirmation-button-ok").click(function () {
        modalConfirmation.action();
    });

    $("#modal-confirmation-button-ng").click(function () {
        modalConfirmation.hide();
    });
    $('#modal-confirmation-button-close').click(function () {
        modalConfirmation.hide();
    });
});

/* 親の高さに追随 */
$(function () {
    $(window).on('resize', function () {
        let elements = $(".follow_parent_height");
        for (let i = 0; i < elements.length; i++) {
            let element = elements[i];
            element.style.height = "0px";
            element.style.height = element.parentNode.clientHeight + "px";
        }
    });

    let elements = $(".follow_parent_height");
    for (let i = 0; i < elements.length; i++) {
        let element = elements[i];
        element.style.height = "0px";
        element.style.height = element.parentNode.clientHeight + "px";
    }
});

/* history.back()実行時 */
window.addEventListener('pageshow', function (event) {
    if (event.persisted) {
        window.location.reload();
    }
});

/* コンボボックス設定 */
$(function () {
    $.widget("custom.combobox", {
        _create: function () {
            this.wrapper = $("<span>")
                .addClass("custom-combobox")
                .insertAfter(this.element);

            this.element.hide();
            this._createAutocomplete();
            this._createShowAllButton();
        },

        _createAutocomplete: function () {
            var selected = this.element.children(":selected"),
                value = selected.val() ? selected.text() : "";

            this.input = $("<input>")
                .appendTo(this.wrapper)
                .val(value)
                .attr("title", "")
                .addClass("custom-combobox form-control")
                .autocomplete({
                    delay: 0,
                    minLength: 0,
                    source: $.proxy(this, "_source")
                })
                .tooltip();

            this._on(this.input, {
                autocompleteselect: function (event, ui) {
                    ui.item.option.selected = true;
                    this._trigger("select", event, {
                        item: ui.item.option
                    });
                },

                autocompletechange: "_removeIfInvalid"
            });
        },

        _createShowAllButton: function () {
            var input = this.input,
                wasOpen = false;

            $("<a>")
                .attr("tabIndex", -1)
                .tooltip()
                .appendTo(this.wrapper)
                .button({
                    icons: {
                        primary: "ui-icon-triangle-1-s"
                    },
                    text: false
                })
                .text("▼")
                .addClass("custom-combobox-toggle")
                .on("mousedown", function () {
                    wasOpen = input.autocomplete("widget").is(":visible");
                })
                .on("click", function () {
                    input.trigger("focus");

                    // Close if already visible
                    if (wasOpen) {
                        return;
                    }

                    // Pass empty string as value to search for, displaying all results
                    input.autocomplete("search", "");
                });
        },

        _source: function (request, response) {
            var matcher = new RegExp($.ui.autocomplete.escapeRegex(request.term), "i");
            response(this.element.children("option").map(function () {
                var text = $(this).text();
                if (this.value && (!request.term || matcher.test(text)))
                    return {
                        label: text,
                        value: text,
                        option: this
                    };
            }));
        },

        _removeIfInvalid: function (event, ui) {

            // Selected an item, nothing to do
            if (ui.item) {
                return;
            }

            // Search for a match (case-insensitive)
            var value = this.input.val(),
                valueLowerCase = value.toLowerCase(),
                valid = false;
            this.element.children("option").each(function () {
                if ($(this).text().toLowerCase() === valueLowerCase) {
                    this.selected = valid = true;
                    return false;
                }
            });

            // Found a match, nothing to do
            if (valid) {
                return;
            }

            // Remove invalid value
            this.element.val("");
            this.input.autocomplete("instance").term = "";
        },

        _destroy: function () {
            this.wrapper.remove();
            this.element.show();
        }
    });
    $(".combobox").combobox();
});

$(function () {
    //find filter
    let input = $('select.filter + span > input.custom-combobox');
    let a = $('select.filter + span > a.custom-combobox-toggle');

    a.text('');
    a.append('<i class="fas fa-filter"></i>')

    input.hide();
    a.addClass('margin-300');

    a.on('click', function () {
        if (input.is(":visible")) {
            input.hide();
            a.addClass('margin-300');
        } else {
            input.show().focus();
            input.autocomplete("search", "");
            a.removeClass('margin-300');
        }
    });
});

$(function () {
    document.querySelectorAll(".custom-select").forEach(function (e, i) {
        const selectedOption = $(e).find(".selected-option");
        const dropdownIcon = $(e).find(".dropdown-icon");
        const optionsContainer = $(e).find(".options-container");
        const options = $(e).find(".custom-option");

        function toggleOptions() {
            $(optionsContainer).toggle();
        }

        $(selectedOption).on("click", toggleOptions);
        $(dropdownIcon).on("click", toggleOptions);

        $(options).each(function(i, option) {
            option.addEventListener("click", function () {
                $(selectedOption).text('');
                $(this).find('span').each(function () {
                    $(selectedOption).append($(this).clone());
                });

                let input = $(e).find('input[type="hidden"]');
                $(input).val($(this).attr('data-value'));
                $(optionsContainer).css('display', 'none');
                input.trigger('change');
            });
        });

        document.addEventListener("click", function (event) {
            if (!e.contains(event.target)) {
                $(optionsContainer).css('display', 'none');
            }
        });
    });
});

let inputElement = document.getElementById('header-admin-permission');
const adminButton = document.getElementById('header-admin-button');
const generalButton = document.getElementById('header-general-button');
if (adminButton && generalButton) {
    if (inputElement.value === 'False') {
        adminButton.classList.remove('select-button')
        generalButton.classList.add('select-button')
    } else {
        generalButton.classList.remove('select-button')
        adminButton.classList.add('select-button')
    }
}