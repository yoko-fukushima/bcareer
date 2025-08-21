@Code
    Dim careerpathStageCode = ViewBag.careerpathStageCode
End Code

@If careerpathStageCode = 1 Then
    @<img src="/img/svg/favorite-6622_06b39549-fcc8-481e-8b3a-8db8d7832179.svg" />
ElseIf careerpathStageCode = 2 Then
    @<img src="/img/svg/favorite-6622_34a230c3-5fd6-47c1-a36b-671927744d0f.svg" />
ElseIf careerpathStageCode = 3 Then
    @<img src="/img/svg/favorite-6622_76d1bc44-6a3d-4a9c-a38c-fff95574bcbd.svg" />
ElseIf careerpathStageCode = 4 Then
    @<img src="/img/svg/star-medal-7798_01890cc9-dfc1-4978-aedd-093dc1532860.svg" />
ElseIf careerpathStageCode = 5 Then
    @<img src="/img/svg/star-medal-7798_00d630f5-242c-45e2-a8de-ece6e400930a.svg" />
ElseIf careerpathStageCode = 6 Then
    @<img src="/img/svg/star-medal-7798_f050e72d-46bb-43f2-ae8f-1a041c6146a0.svg" />
ElseIf careerpathStageCode = 7 Then
    @<img src="/img/svg/medal-7797_d2d06b87-4817-420d-adf4-084144b10789.svg" />
ElseIf careerpathStageCode = 8 Then
    @<img src="/img/svg/medal-7797_a822dc59-d650-4ea4-9e28-0b6a2cfedd74.svg" />
ElseIf careerpathStageCode = 9 Then
    @<img src="/img/svg/medal-7797_1e045871-08c8-49f1-8808-8d51a31fd892.svg" />
ElseIf careerpathStageCode = 10 Then
    @<img src="/img/svg/trophy-7803_738699d2-417c-444f-8260-d441d72b33bd.svg" />
ElseIf careerpathStageCode = 11 Then
    @<img src="/img/svg/Medal11.png" width="70" height="70" class="new-stage-image" />
ElseIf careerpathStageCode = 12 Then
    @<img src="/img/svg/Medal12.png" width="70" height="70" class="new-stage-image" />
ElseIf careerpathStageCode = 13 Then
    @<img src="/img/svg/Medal13.png" width="70" height="70" class="new-stage-image" />
ElseIf careerpathStageCode = 14 Then
    @<img src="/img/svg/Medal14.png" width="70" height="70" class="new-stage-image" />
ElseIf careerpathStageCode = 15 Then
    @<img src="/img/svg/Medal15.png" width="70" height="70" class="new-stage-image" />
End If