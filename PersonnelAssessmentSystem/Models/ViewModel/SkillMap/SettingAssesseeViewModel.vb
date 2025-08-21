Public Class SettingAssesseeViewModel
    Public Property Evaluator As New EmployeeListViewModel
    Public Property Evaluateds As New List(Of SettingAssessee)
End Class

Public Class SettingAssessee
    Public Property Employee As New EmployeeListViewModel
    Public Property IsPermission As Boolean
End Class
