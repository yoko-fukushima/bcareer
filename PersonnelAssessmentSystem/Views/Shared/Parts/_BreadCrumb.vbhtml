@Code
    Dim urls = New BreadCrumbUtil(Request, Session).getBreadCrumb()
    Dim breadCrumbIndex = 0
End Code

<section class="l-breadcrumb">
    <ul>
        @For i = 0 To urls.Count - 1 Step 1
            @If i = urls.Count - 1 Then
                @<li>@urls(i).name</li>
            Else
                @<li><a href="@urls(i).url">@urls(i).name</a></li>
            End If
        Next
    </ul>
</section>