$(function () {
    $('.nav_drawer_button').click(function () {
        $(this).toggleClass('active');
        $('.nav_drawer_bg').fadeToggle();
        $('nav').toggleClass('open');

        if ($('nav').hasClass('open') == true) {
            // メニューを開いたとき
            $('body').addClass('forBodyHiddenScrollBar');
            $('footer').attr('style','display:none');
            var pos;
            pos = window.scrollY;
            $('.scrollPos').val(pos);
            $('.nav_drawer_menu').addClass('nav_drawer_button_ScrollRock');
            $('.l-page-wrapp').attr('style', 'position:relative;top:-' + pos + 'px;');
            $('.sideMenuList').addClass('adjustSideMenuOpenBtn');
        } else {
            // メニューを閉じたとき
            $('body').removeClass('forBodyHiddenScrollBar');
            $('.l-page-wrapp').removeAttr('style');
            $('footer').removeAttr('style');
            $('.nav_drawer_menu').removeClass('nav_drawer_button_ScrollRock');
            window.scrollTo(0, $('.scrollPos').val());
            $('.nav_drawer_button').removeClass('active');
            $('.sideMenuList').removeClass('adjustSideMenuOpenBtn');
        };
    })

    // メニュー表示中、メニュー以外をクリックしたイベント
    $('.nav_drawer_bg').click(function () {
        $('body').removeClass('forBodyHiddenScrollBar');
        $('.l-page-wrapp').removeAttr("style");
        $('footer').removeAttr('style');
        $('.nav_drawer_menu').removeClass('nav_drawer_button_ScrollRock');
        window.scrollTo(0, $('.scrollPos').val());

        $(this).fadeOut();
        $('.nav_drawer_button').removeClass('active');
        $('.sideMenuList').removeClass('adjustSideMenuOpenBtn');
        $('nav').removeClass('open');
    });
})

jQuery(function($){
  $('.tab').click(function(){
    $('.is-active').removeClass('is-active');
    $(this).addClass('is-active');
    $('.is-show').removeClass('is-show');
    // クリックしたタブからインデックス番号を取得
    const index = $(this).index();
    // クリックしたタブと同じインデックス番号をもつコンテンツを表
    $('.panel').eq(index).addClass('is-show');
  });
});

