$(document).ready(function () {
    $('.section-toggle').each(function () {
        const $toggle = $(this);
        const setToggle = (isOpen) => {
            $toggle.find('i').attr('class', isOpen ? 'fe-chevron-up' : 'fe-chevron-down');
            $toggle.find('span').text(isOpen ? 'Hide' : 'Show');
        };

        $($toggle.data('target'))
            .on('show.bs.collapse', () => setToggle(true))
            .on('hide.bs.collapse', () => setToggle(false));
    });
});
