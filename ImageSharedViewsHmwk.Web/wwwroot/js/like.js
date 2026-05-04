
$(() => {

    const id = $("#image-id").val();

    $.get('/home/getlikedimageids', function (likedIds) {
        if (likedIds.includes(parseInt(id))) {
            console.log(likedIds);
            console.log(id);
            $("#like-button").prop('disabled', true);
        }
    });

    updateLikes();

    setInterval(() => {
        updateLikes();
    }, 1000);

    $("#like-button").on('click', function () {
        $.post('/home/addlike', { id }, function () {
            updateLikes();
            $("#like-button").prop('disabled', true);
        });
    });

    function updateLikes() {
        $.get(`/home/getlikes`, { id }, function (likes) {
            $("#likes-count").text(likes);
        });
    }
});
