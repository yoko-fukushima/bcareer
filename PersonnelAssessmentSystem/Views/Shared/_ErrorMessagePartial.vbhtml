@If ViewBag.ErrorMessage <> Nothing Then
    @<div class="bg-danger">@ViewBag.ErrorMessage</div>
End If

