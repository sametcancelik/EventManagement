$(function () {
    let currentPage = 1;
    const listBody = $('#userListBody');
    const prevBtn = $('#prevPageBtn');
    const nextBtn = $('#nextPageBtn');
    const form = $('#userForm');
    const resetBtn = $('#resetBtn');
    const idInput = $('#userId');
    const nameInput = $('#name');
    const emailInput = $('#email');
    const genderInput = $('#gender');
    const statusInput = $('#status');

    function toast(msg) { alert(msg); }

    function renderList(page) {
        $.get('/GoUsers/List', { page: page }).done(function (html) {
            listBody.html(html);
        });
        history.replaceState({}, '', `?page=${page}`);
    }

    function loadFromUrl() {
        const params = new URLSearchParams(location.search);
        currentPage = parseInt(params.get('page') || '1');
        renderList(currentPage);
        
        const userId = params.get('userId');
        if (userId) {
            $.get('/GoUsers/Get', { id: userId }).done(function (res) {
                if (res && res.isSuccess) fillForm(res.data);
            });
        }
    }

    function fillForm(u) {
        idInput.val(u?.id || '');
        nameInput.val(u?.name || '');
        emailInput.val(u?.email || '');
        genderInput.val(u?.gender || 'male');
        statusInput.val(u?.status || 'active');
        
        const url = new URL(location.href);
        url.searchParams.set('userId', u.id);
        history.pushState({}, '', url.toString());
    }

    listBody.on('click', '[data-edit]', function () {
        const id = $(this).attr('data-edit');
        $.get('/GoUsers/Get', { id: id }).done(function (res) {
            if (res && res.isSuccess) fillForm(res.data);
            else alert(res.errors?.join(', ') || 'Hata oluştu.');
        });
    });

    listBody.on('click', '[data-del]', function () {
        const id = $(this).attr('data-del');
        if (!confirm('Silmek istediğinize emin misiniz?')) return;
        
        $.ajax({ 
            url: `/GoUsers/Delete?id=${id}`, 
            method: 'DELETE' 
        }).done(function (res) {
            if (res && res.isSuccess) { 
                renderList(currentPage); 
                toast(res.message || 'Başarıyla silindi.'); 
            }
            else alert(res.errors?.join(', ') || 'Silme işlemi başarısız.');
        });
    });

    form.on('submit', function (e) {
        e.preventDefault();
        const payload = { 
            name: nameInput.val(), 
            email: emailInput.val(), 
            gender: genderInput.val(), 
            status: statusInput.val() 
        };

        const userId = idInput.val();

        if (userId) {
            $.ajax({
                url: `/GoUsers/Update?id=${userId}`, 
                method: 'PUT',
                contentType: 'application/json', 
                data: JSON.stringify(payload)
            }).done(function (res) {
                if (res && res.isSuccess) { 
                    renderList(currentPage); 
                    toast(res.message || 'Güncellendi');
                }
                else alert(res.errors?.join(', ') || 'Güncelleme hatası.');
            });
        } else {
            $.ajax({
                url: '/GoUsers/Create', 
                method: 'POST',
                contentType: 'application/json', 
                data: JSON.stringify(payload)
            }).done(function (res) {
                if (res && res.isSuccess) { 
                    renderList(currentPage); 
                    toast(res.message || 'Oluşturuldu');
                    resetBtn.click();
                }
                else alert(res.errors?.join(', ') || 'Ekleme hatası.');
            });
        }
    });

    resetBtn.on('click', function () {
        idInput.val('');
        const url = new URL(location.href);
        url.searchParams.delete('userId');
        history.pushState({}, '', url.toString());
    });

    prevBtn.on('click', function () {
        if (currentPage > 1) {
            currentPage -= 1;
            renderList(currentPage);
        }
    });

    nextBtn.on('click', function () {
        currentPage += 1;
        renderList(currentPage);
    });

    window.addEventListener('popstate', loadFromUrl);
    loadFromUrl();
});