$(function () {
  const container = $('[data-event-id]');
  if (!container.length) return;
  const eventId = container.attr('data-event-id');
  const attendeesContainer = $('#attendeesContainer');
  const select = $('#participantSelect');
  $('#addParticipantBtn').on('click', function () {
    const pid = select.val();
    if (!pid) return;
    $.ajax({
      url: '/Events/AddAttendee',
      method: 'POST',
      data: { eventId: eventId, participantId: pid }
    }).done(function (res) {
      if (res && res.isSuccess) {
        attendeesContainer.html(res.data || '');
        select.find('option[value="' + pid + '"]').remove();
      } else {
        alert((res && res.errors && res.errors.join(', ')) || 'İşlem başarısız.');
      }
    }).fail(function () { alert('İşlem başarısız.'); });
  });
  attendeesContainer.on('click', '[data-remove]', function (e) {
    const pid = $(this).attr('data-remove');
    const pName = $(this).attr('data-name');
    $.ajax({
      url: '/Events/RemoveAttendee',
      method: 'POST',
      data: { eventId: eventId, participantId: pid }
    }).done(function (res) {
      if (res && res.isSuccess) {
        attendeesContainer.html(res.data || '');
        if (select.find('option[value="' + pid + '"]').length === 0) {
          select.append(new Option(pName, pid));
        }
      } else {
        alert((res && res.errors && res.errors.join(', ')) || 'İşlem başarısız.');
      }
    }).fail(function () { alert('İşlem başarısız.'); });
  });
});
