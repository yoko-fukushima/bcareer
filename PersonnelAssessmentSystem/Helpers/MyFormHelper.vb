Imports System.Linq.Expressions
Imports System.Runtime.CompilerServices
Imports System.Runtime.InteropServices

Public Module MyFormHelper

    Public Function CustomSubmit(Optional value As String = "設定",
                                 Optional id As String = "",
                                 Optional clazz As String = "") As MvcHtmlString
        Dim base = "" +
            "<div class='form-button'>" +
            "    <input type='submit' id='{0}' class='btn btn-default ex-form-submit-button {1}' value='{2}' />" +
            "</div>"

        Dim build = String.Format(base, id, clazz, value)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ButtonJS(self As UrlHelper,
                           dispValue As String,
                           js As String,
                           Optional id As String = "",
                           Optional clazz As String = "",
                           Optional name As String = "",
                           Optional value As String = "",
                           Optional tabindex As Integer = 0) As MvcHtmlString

        Dim props = ""
        If tabindex <> 0 Then
            props = String.Format("tabindex='{0}'", tabindex)
        End If
        Dim base = "" +
            "<div class='form-button'>" +
            "    <button type='submit' onclick='{1}' id='{2}' class='btn btn-default {3}' name='{4}' value='{5}' {6}>{0}</button>" +
            "</div>"

        Dim build = String.Format(base, dispValue, js, id, clazz, name, value, props)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ButtonReturn(self As UrlHelper,
                           Optional dispValue As String = "戻る",
                           Optional id As String = "",
                           Optional clazz As String = "",
                           Optional name As String = "",
                           Optional value As String = "") As MvcHtmlString
        Dim base = "" +
            "<div class='form-button'>" +
            "    <button type='button' onclick='button.backToBreadCrumb()' id='{1}' class='btn btn-default {2}' name='{3}' value='{4}' >{0}</button>" +
            "</div>"

        Dim build = String.Format(base, dispValue, id, clazz, name, value)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function Button(self As UrlHelper,
                           value As String,
                           action As String,
                           controller As String,
                           Optional options As Object = Nothing,
                           Optional isOpenTab As Boolean = False,
                           Optional id As String = "",
                           Optional clazz As String = "") As MvcHtmlString
        Dim target = ""
        If isOpenTab Then
            target = "target='_blank' rel'noopener noreferrer'"
        End If
        Dim base = "" +
            "<div class='form-button'>" +
            "    <a href='{1}' id='{2}' class='btn btn-default {3}' {4}>{0}</a>" +
            "</div>"

        Dim build = String.Format(base, value, self.Action(action, controller, options), id, clazz, target)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ButtonNoAction(self As UrlHelper,
                           value As String,
                           Optional id As String = "",
                           Optional clazz As String = "") As MvcHtmlString
        Dim base = "" +
            "<div class='form-button'>" +
            "    <input type='button' value='{0}' id='{1}' class='btn btn-default {2}' />" +
            "</div>"

        Dim build = String.Format(base, value, id, clazz)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function CustomActionLink(Of TModel)(self As HtmlHelper(Of TModel),
                                                inkText As String,
                                                actionName As String,
                                                Optional routeValues As Object = Nothing) As MvcHtmlString
        Dim form = New MvcHtmlString("")
        If Not String.IsNullOrWhiteSpace(inkText) Then
            form = self.ActionLink(inkText, actionName, routeValues)
        End If

        Return form
    End Function

    <Extension()>
    Public Function CustomActionLink(Of TModel)(self As HtmlHelper(Of TModel),
                                                inkText As String,
                                                actionName As String,
                                                controllerName As String,
                                                Optional routeValues As Object = Nothing,
                                                Optional htmlAttributes As Object = "") As MvcHtmlString
        Dim form = New MvcHtmlString("")
        If Not String.IsNullOrWhiteSpace(inkText) Then
            form = self.ActionLink(inkText, actionName, controllerName, routeValues, htmlAttributes)
        End If

        Return form
    End Function

    <Extension()>
    Public Function CustomBeginForm(Of TModel)(self As HtmlHelper(Of TModel),
                                               actionName As String,
                                               controllerName As String,
                                               Optional method As FormMethod = FormMethod.Post,
                                               Optional clazz As String = "",
                                               Optional routeValues As Object = "",
                                               Optional enctype As Object = "",
                                               Optional id As String = "main-form") As MvcForm

        Dim props = New With {
            .class = "form-horizontal " + clazz,
            .role = "form",
            id,
            enctype
        }

        Dim form = self.BeginForm(actionName, controllerName, routeValues, method, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomTextBoxFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                           expression As Expression(Of Func(Of TModel, TProperty)),
                                                           Optional clazz As String = "",
                                                           Optional id As String = "",
                                                           Optional placeholder As String = "",
                                                           Optional tabindex As Integer = 0,
                                                           Optional isDisabled As Boolean = False,
                                                           Optional sideText As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-control ex-form-text " + clazz}
        }
        If isDisabled Then
            props.Add("disabled", "disabled")
        End If
        If id <> "" Then
            props.Add("id", id)
        End If
        If placeholder <> "" Then
            props.Add("placeholder", placeholder)
        End If
        If tabindex <> 0 Then
            props.Add("tabindex", tabindex)
        End If

        Dim inputBox = self.TextBoxFor(expression, props)

        Dim result As String = $"<div class='input-with-text'>{inputBox.ToHtmlString()}<span class='side-text'>{sideText}</span></div>"

        Return MvcHtmlString.Create(result)
    End Function

    <Extension()>
    Public Function CustomDisplayFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                           expression As Expression(Of Func(Of TModel, TProperty)),
                                                           Optional clazz As String = "",
                                                           Optional id As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-control ex-form-display " + clazz}
        }

        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.DisplayFor(expression, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomLabelFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                           expression As Expression(Of Func(Of TModel, TProperty)),
                                                           Optional clazz As String = "",
                                                           Optional id As String = "",
                                                           Optional labelName As String = "") As MvcHtmlString
        Dim tmpClazz = "form-item_ttl ex-form-label " + clazz

        Dim props As New Dictionary(Of String, Object) From {
            {"class", tmpClazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form
        If labelName = "" Then
            form = self.LabelFor(expression, props)
        Else
            form = self.LabelFor(expression, labelName, props)
        End If

        Return form
    End Function

    <Extension()>
    Public Function CustomNormalLabelFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                           expression As Expression(Of Func(Of TModel, TProperty)),
                                                           Optional clazz As String = "",
                                                           Optional id As String = "") As MvcHtmlString
        Dim tmpClazz = "ex-form-label " + clazz
        Dim props As New Dictionary(Of String, Object) From {
            {"class", tmpClazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.LabelFor(expression, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomPasswordFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                            expression As Expression(Of Func(Of TModel, TProperty)),
                                                            Optional clazz As String = "",
                                                            Optional id As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-control ex-form-password " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.PasswordFor(expression, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomDisplayTextFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                               expression As Expression(Of Func(Of TModel, TProperty))) As MvcHtmlString

        Dim form = self.DisplayTextFor(expression)

        Return form
    End Function

    <Extension()>
    Public Function CustomTextAreaFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                            expression As Expression(Of Func(Of TModel, TProperty)),
                                                            Optional isDisabled As Boolean = False,
                                                            Optional rows As Integer = 2,
                                                            Optional cols As Integer = 20,
                                                            Optional clazz As String = "",
                                                            Optional id As String = "",
                                                            Optional tabindex As Integer = 0) As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-control ex-form-textarea " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If
        If isDisabled Then
            props.Add("disabled", "disabled")
        End If
        If tabindex <> 0 Then
            props.Add("tabindex", tabindex)
        End If

        Dim form = self.TextAreaFor(expression, rows, cols, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomCheckBoxFor(Of TModel)(self As HtmlHelper(Of TModel),
                                                 expression As Expression(Of Func(Of TModel, Boolean)),
                                                 Optional clazz As String = "",
                                                 Optional id As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "custom-control-input ex-form-checkbox " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.CheckBoxFor(expression, props)

        Return form
    End Function


    <Extension()>
    Public Function CustomRadioButtonFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                               expression As Expression(Of Func(Of TModel, TProperty)),
                                                               value As Object,
                                                               Optional clazz As String = "",
                                                               Optional id As String = "",
                                                               Optional isDisabled As Boolean = False) As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "ex-form-radio-button " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.RadioButtonFor(expression, value, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomDropDownListFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                expression As Expression(Of Func(Of TModel, TProperty)),
                                                                selectList As IEnumerable(Of System.Web.Mvc.SelectListItem),
                                                                Optional optionlLabel As String = "選択してください。",
                                                                Optional clazz As String = "",
                                                                Optional id As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-control ex-form-drop-down-list " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.DropDownListFor(expression, selectList, optionlLabel, props)

        Return form
    End Function

    <Extension()>
    Public Function CustomRadioButtonBooleanFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz1 As String = "",
                                                              Optional clazz2 As String = "",
                                                              Optional id1 As String = "",
                                                              Optional id2 As String = "",
                                                              Optional text1 As String = "はい",
                                                              Optional text2 As String = "いいえ") As MvcHtmlString
        Dim base = "{0}" +
                   "<label for='{1}'>{2}</label>" +
                   "{3}" +
                   "<label for='{4}'>{5}</label>"

        Dim button1 = self.CustomRadioButtonFor(expression, True, clazz:=clazz1, id:=id1)
        Dim button2 = self.CustomRadioButtonFor(expression, False, clazz:=clazz2, id:=id2)

        Dim build = String.Format(base, button1, id1, text1, button2, id2, text2)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function CustomValidationMessageFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                     expression As Expression(Of Func(Of TModel, TProperty)),
                                                                     Optional validatinMessage As String = "",
                                                                     Optional clazz As String = "",
                                                                     Optional id As String = "") As MvcHtmlString
        Dim props As New Dictionary(Of String, Object) From {
            {"class", "form-validation " + clazz}
        }
        If id <> "" Then
            props.Add("id", id)
        End If

        Dim form = self.ValidationMessageFor(expression, validatinMessage, props)

        Return form
    End Function

    <Extension()>
    Public Function ComponentTextBoxFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz As String = "",
                                                              Optional clazzLabel As String = "",
                                                              Optional clazzValidation As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional id As String = "",
                                                              Optional idLabel As String = "",
                                                              Optional idValidation As String = "",
                                                              Optional startString As String = "",
                                                              Optional endString As String = "",
                                                              Optional idParent As String = "",
                                                              Optional placeholder As String = "",
                                                              Optional isDisabled As Boolean = False,
                                                              Optional isValidation As Boolean = True,
                                                              Optional labelName As String = "",
                                                              Optional sideText As String = "") As MvcHtmlString

        Dim base = "" +
            "<div class='form-item' id={0}>" +
            "    {1}" +
            "    <div class='form-item_validation_wrapper {2}'>" +
            "        <div class='form-item_answer'>" +
            "            {3}{4}{5}" +
            "        </div>" +
            "        <div class='form-item_validation'>{6}</div>" +
            "    </div>" +
            "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel, labelName:=labelName)
        Dim form = self.CustomTextBoxFor(expression, clazz:=clazz, id:=id, isDisabled:=isDisabled, placeholder:=placeholder, sideText:=sideText)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, idParent, label, clazzInputWrapp, startString, form, endString, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentTextFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazzLabel As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional idLabel As String = "",
                                                              Optional idParent As String = "") As MvcHtmlString

        Dim base = "" +
            "<div class='form-item' id={0}>" +
            "    {1}" +
            "    <div class='form-item_validation_wrapper {2}'>" +
            "        <div class='form-item_answer'>" +
            "            {3}" +
            "        </div>" +
            "    </div>" +
            "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.CustomDisplayTextFor(expression)

        Dim build = String.Format(base, idParent, label, clazzInputWrapp, form)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentTextBoxFor2(Of TModel, TProperty1, TProperty2)(
                                                           self As HtmlHelper(Of TModel),
                                                           expression1 As Expression(Of Func(Of TModel, TProperty1)),
                                                           expression2 As Expression(Of Func(Of TModel, TProperty2)),
                                                           Optional clazz As String = "",
                                                           Optional clazzLabel As String = "",
                                                           Optional clazzValidation As String = "",
                                                           Optional clazzInputWrapp As String = "",
                                                           Optional id1 As String = "",
                                                           Optional id2 As String = "",
                                                           Optional idLabel1 As String = "",
                                                           Optional idLabel2 As String = "",
                                                           Optional idValidation1 As String = "",
                                                           Optional idValidation2 As String = "",
                                                           Optional customLabel As String = "",
                                                           Optional startString As String = "",
                                                           Optional middleString As String = "",
                                                           Optional endString As String = "",
                                                           Optional isValidation As Boolean = True) As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}{1}" +
                    "    <div class='form-item_validation_wrapper {2}'>" +
                    "        <div class='form-item_answer'>" +
                    "            {3}{4}{5}{6}{7}" +
                    "        </div>" +
                    "        <div class='form-item_validation'>{8}{9}</div>" +
                    "    </div>" +
                    "</div>"

        Dim label1 = New MvcHtmlString("")
        Dim label2 = New MvcHtmlString("")
        If customLabel <> "" Then
            label1 = self.Label(customLabel, New With {.class = "form-item_ttl ex-form-label " + clazzLabel})
        Else
            label1 = self.CustomLabelFor(expression1, clazz:=clazzLabel, id:=idLabel1)
            label2 = self.CustomLabelFor(expression2, clazz:=clazzLabel, id:=idLabel2)
        End If
        Dim form1 = self.CustomTextBoxFor(expression1, clazz:=clazz, id:=id1)
        Dim form2 = self.CustomTextBoxFor(expression2, clazz:=clazz, id:=id2)
        Dim validation1 = New MvcHtmlString("")
        Dim validation2 = New MvcHtmlString("")
        If isValidation Then
            validation1 = self.CustomValidationMessageFor(expression1, clazz:=clazzValidation, id:=idValidation1)
            validation2 = self.CustomValidationMessageFor(expression2, clazz:=clazzValidation, id:=idValidation2)
        End If

        Dim build = String.Format(base, label1, label2, clazzInputWrapp, startString, form1, middleString, form2, endString, validation1, validation2)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentPasswordFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                               expression As Expression(Of Func(Of TModel, TProperty)),
                                                               Optional clazz As String = "",
                                                               Optional clazzLabel As String = "",
                                                               Optional clazzValidation As String = "",
                                                               Optional clazzInputWrapp As String = "",
                                                               Optional id As String = "",
                                                               Optional idLabel As String = "",
                                                               Optional idValidation As String = "",
                                                               Optional isValidation As Boolean = True) As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}" +
                    "    <div class='form-item_validation_wrapper {1}'>" +
                    "        <div class='form-item_answer'>" +
                    "            {2}" +
                    "        </div>" +
                    "        <div class='form-item_validation'>{3}</div>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.CustomPasswordFor(expression, clazz:=clazz, id:=id)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, label, clazzInputWrapp, form, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentRadioButtonBooleanFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz As String = "",
                                                              Optional clazzLabel As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional id1 As String = "",
                                                              Optional id2 As String = "",
                                                              Optional text1 As String = "はい",
                                                              Optional text2 As String = "いいえ",
                                                              Optional idLabel As String = "") As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}" +
                    "    <div class='form-item_answer {1}'>" +
                    "        <p class='form-control-static'>" +
                    "            {2}<label for='{3}'>{4}</label>" +
                    "            {5}<label for='{6}'>{7}</label>" +
                    "        </p>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim button1 = self.CustomRadioButtonFor(expression, True, clazz:=clazz, id:=id1)
        Dim button2 = self.CustomRadioButtonFor(expression, False, clazz:=clazz, id:=id2)

        Dim build = String.Format(base, label, clazzInputWrapp, button1, id1, text1, button2, id2, text2)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentDisplayTextFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                  expression As Expression(Of Func(Of TModel, TProperty)),
                                                                  Optional clazzLabel As String = "",
                                                                  Optional clazzInputWrapp As String = "",
                                                                  Optional idLabel As String = "") As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}" +
                    "    <div class='form-item_answer {1}'>" +
                    "        <p class='form-control-static'>{2}</p>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.CustomDisplayTextFor(expression)

        Dim build = String.Format(base, label, clazzInputWrapp, form)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentTextAreaFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                               expression As Expression(Of Func(Of TModel, TProperty)),
                                                               Optional cols As Integer = 2,
                                                               Optional rows As Integer = 2,
                                                               Optional isDisabled As Boolean = False,
                                                               Optional clazz As String = "",
                                                               Optional clazzLabel As String = "",
                                                               Optional clazzInputWrapp As String = "",
                                                               Optional clazzValidation As String = "",
                                                               Optional id As String = "",
                                                               Optional idLabel As String = "",
                                                               Optional idValidation As String = "",
                                                               Optional isValidation As Boolean = True,
                                                               Optional labelName As String = "") As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}" +
                    "    <div class='form-item_validation_wrapper {1}'>" +
                    "        <div class='form-item_answer'>" +
                    "            {2}" +
                    "        </div>" +
                    "        <div class='form-item_validation'>{3}</div>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel, labelName:=labelName)
        Dim form = self.CustomTextAreaFor(expression, isDisabled:=isDisabled, cols:=cols, rows:=rows, clazz:=clazz, id:=id)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, label, clazzInputWrapp, form, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentDatePickerFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz As String = "",
                                                              Optional clazzLabel As String = "",
                                                              Optional clazzValidation As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional id As String = "",
                                                              Optional idLabel As String = "",
                                                              Optional idValidation As String = "",
                                                              Optional startString As String = "",
                                                              Optional endString As String = "",
                                                              Optional isValidation As Boolean = True) As MvcHtmlString
        Dim base = "" +
            "<div class='form-item'>" +
            "    {0}" +
            "    <div class='form-item_validation_wrapper {1}'>" +
            "        <div class='form-item_answer'>" +
            "            {2}{3}{4}" +
            "        </div>" +
            "        <div class='form-item_validation'>{5}</div>" +
            "    </div>" +
            "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.TextBoxFor(expression, New With {.class = "datepicker " + clazz, id})

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, label, clazzInputWrapp, startString, form, endString, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentCheckBoxFor(Of TModel)(self As HtmlHelper(Of TModel),
                                                    expression As Expression(Of Func(Of TModel, Boolean)),
                                                    Optional clazz As String = "",
                                                    Optional clazzLabel As String = "",
                                                    Optional clazzValidation As String = "",
                                                    Optional id As String = "",
                                                    Optional idLabel As String = "",
                                                    Optional idValidation As String = "",
                                                    Optional isValidation As Boolean = True,
                                                    Optional labelName As String = "") As MvcHtmlString
        Dim base = "" +
            "<div class='custom-control custom-checkbox'>" +
            "    {0}{1}{2}" +
            "</div>"

        Dim form = self.CustomCheckBoxFor(expression, clazz:=clazz, id:=id)
        Dim label = self.CustomLabelFor(expression, clazz:="custom-control-input " + clazzLabel, id:=idLabel, labelName:=labelName)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, form, label, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentDropDownListFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                   Expression As Expression(Of Func(Of TModel, TProperty)),
                                                                   selectList As System.Collections.Generic.IEnumerable(Of System.Web.Mvc.SelectListItem),
                                                                   Optional optionlLabel As String = "選択してください。",
                                                                   Optional label As String = "",
                                                                   Optional clazz As String = "",
                                                                   Optional clazzLabel As String = "",
                                                                   Optional clazzValidation As String = "",
                                                                   Optional clazzInputWrapp As String = "",
                                                                   Optional id As String = "",
                                                                   Optional idLabel As String = "",
                                                                   Optional idValidation As String = "",
                                                                   Optional idParent As String = "",
                                                                   Optional isValidation As Boolean = True) As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item' id='{0}'>" +
                    "    {1}" +
                    "    <div class='form-item_validation_wrapper {2}'>" +
                    "        <div class='form-item_answer'>" +
                    "            {3}" +
                    "        </div>" +
                    "        <div class='form-item_validation'>{4}</div>" +
                    "    </div>" +
                    "</div>"

        Dim l = self.CustomLabelFor(Expression, labelName:=label, clazz:=clazzLabel, id:=idLabel).ToString

        Dim form = self.CustomDropDownListFor(Expression, selectList, optionlLabel, clazz:=clazz, id:=id)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(Expression, clazz:=clazzValidation, id:=idValidation)
        End If
        Dim build = String.Format(base, idParent, l, clazzInputWrapp, form, validation)

        Return New MvcHtmlString(build)
    End Function


    <Extension()>
    Public Function ComponentDropDownListAndButtonFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                   expression As Expression(Of Func(Of TModel, TProperty)),
                                                                   selectList As System.Collections.Generic.IEnumerable(Of System.Web.Mvc.SelectListItem),
                                                                   Optional optionlLabel As String = "選択してください。",
                                                                   Optional buttonName As String = "更新",
                                                                   Optional clazz As String = "",
                                                                   Optional clazzLabel As String = "",
                                                                   Optional clazzValidation As String = "",
                                                                   Optional clazzInputWrapp As String = "",
                                                                   Optional id As String = "",
                                                                   Optional idLabel As String = "",
                                                                   Optional idValidation As String = "",
                                                                   Optional idButton As String = "",
                                                                   Optional idParent As String = "",
                                                                   Optional isValidation As Boolean = True) As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item' id='{0}'>" +
                    "    {1}" +
                    "    <div class='form-item_validation_wrapper {2}'>" +
                    "        <div class='form-item_answer'>" +
                    "            {3}" +
                    "            <button type='button' class='btn btn-success' id='{4}'>{5}</button>" +
                    "        </div>" +
                    "        <div class='form-item_validation'>{6}</div>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.CustomDropDownListFor(expression, selectList, optionlLabel, clazz:=clazz, id:=id)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If
        Dim build = String.Format(base, idParent, label, clazzInputWrapp, form, idButton, buttonName, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentZipCodeFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression1 As Expression(Of Func(Of TModel, TProperty)),
                                                              expression2 As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz As String = "") As MvcHtmlString
        Dim middleString = "<span>-</span>"
        Dim endString = "&ensp;" +
            "<button type='button' class='btn btn-success' id='search-zip'>" +
            "    <span class='fa fa-search' aria-hidden='true'></span>検索" +
            "</button>"
        Dim form = self.ComponentTextBoxFor2(expression1, expression2, id1:="zip1", id2:="zip2", clazz:=clazz, middleString:=middleString, endString:=endString, customLabel:="郵便番号")

        Return form
    End Function

    <Extension()>
    Public Function ComponentCoreValueSheetFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                    expression1 As Expression(Of Func(Of TModel, TProperty)),
                                                                    expression2 As Expression(Of Func(Of TModel, TProperty)),
                                                                    label As String) As MvcHtmlString
        Dim base = "" +
            "<tr>" +
            "    <td>{0}</td>" +
            "    <td>" +
            "        {1}{2}" +
            "    </td>" +
            "    <td>" +
            "        {3}{4}" +
            "    </td>" +
            "</tr>"

        Dim label1 = label
        Dim form1 = self.CustomTextBoxFor(expression1, clazz:="w100")
        Dim form2 = self.CustomTextAreaFor(expression2, clazz:="w100", rows:=10, cols:=20)
        Dim validation1 = self.CustomValidationMessageFor(expression1)
        Dim validation2 = self.CustomValidationMessageFor(expression2)

        Dim build = String.Format(base, label1, form1, validation1, form2, validation2)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentCoreValueSheetEvaluationFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                    no As Integer,
                                                                    expression1 As Expression(Of Func(Of TModel, TProperty)),
                                                                    expression2 As Expression(Of Func(Of TModel, TProperty)),
                                                                    expression3 As Expression(Of Func(Of TModel, Integer)),
                                                                    selectList As IEnumerable(Of SelectListItem),
                                                                    Optional onlyDisplay As Boolean = False,
                                                                    Optional clazz As String = "") As MvcHtmlString
        Dim base = "" +
            "<tr>" +
            "    <td>{0}</td>" +
            "    <td>{1}</td>" +
            "    <td>{2}</td>" +
            "    <td class='grade-text'>{3}</td>" +
            "</tr>"

        Dim label1 = no
        Dim form1 = self.CustomDisplayTextFor(expression1)
        Dim form2 = self.CustomDisplayTextFor(expression2)

        ' ASP.NETの公式には値の取得方法の記載がないが、以下ソースからModelの値の取得方法を転用
        ' https://github.com/aspnet/AspNetWebStack/blob/master/src/System.Web.Mvc/Html/TextAreaExtensions.cs
        Dim value = ModelMetadata.FromLambdaExpression(expression3, self.ViewData).Model.ToString()
        Dim form3 = self.CustomDropDownListFor(expression3, FormatUtil.ConvertList(selectList, value), clazz:="w100 " + clazz, optionlLabel:="-")

        If onlyDisplay Then
            Dim selectListValue = selectList.FirstOrDefault(Function(a) a.Value = value)
            form3 = New MvcHtmlString("-")
            If selectListValue IsNot Nothing Then
                form3 = New MvcHtmlString(selectListValue.Text)
            End If
        End If

        Dim build = String.Format(base, label1, form1, form2, form3)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentStageSetButtonBooleanFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression1 As Expression(Of Func(Of TModel, TProperty)),
                                                              expression2 As Expression(Of Func(Of TModel, TProperty)),
                                                              Optional clazz1 As String = "",
                                                              Optional clazz2 As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional id As String = "",
                                                              Optional idLabel As String = "") As MvcHtmlString
        Dim base = "" +
                    "<div class='form-item'>" +
                    "    {0}" +
                    "    <div class='form-item_answer half {1}'>" +
                    "        <div class='stage-setting_a {2}'>" +
                    "            <p class='form-control-static'>{3}</p>" +
                    "        </div>" +
                    "        <div class='stage-setting_b {4}'>" +
                    "            <p class='form-control-static'>{5}</p>" +
                    "        </div>" +
                    "    </div>" +
                    "</div>"

        Dim label = self.CustomLabelFor(expression1, clazz:="half", id:=idLabel)
        Dim button1 = self.CustomRadioButtonBooleanFor(expression1, text1:=" する　", text2:=" しない", id1:=id + "1", id2:=id + "2")
        Dim button2 = self.CustomRadioButtonBooleanFor(expression2, text1:=" する　", text2:=" しない", id1:=id + "3", id2:=id + "4")

        Dim build = String.Format(base, label, clazzInputWrapp, clazz1, button1, clazz2, button2)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentTextBoxWithPullDownFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                              expression As Expression(Of Func(Of TModel, TProperty)),
                                                              expressionDDL As Expression(Of Func(Of TModel, TProperty)),
                                                              selectList As System.Collections.Generic.IEnumerable(Of System.Web.Mvc.SelectListItem),
                                                              Optional clazz As String = "",
                                                              Optional clazzLabel As String = "",
                                                              Optional clazzValidation As String = "",
                                                              Optional clazzInputWrapp As String = "",
                                                              Optional id As String = "",
                                                              Optional ddlId As String = "",
                                                              Optional idLabel As String = "",
                                                              Optional idValidation As String = "",
                                                              Optional startString As String = "",
                                                              Optional endString As String = "",
                                                              Optional idParent As String = "",
                                                              Optional placeholder As String = "",
                                                              Optional isDisabled As Boolean = False,
                                                              Optional isValidation As Boolean = True) As MvcHtmlString

        Dim base = "" +
            "<div class='form-item' id={0}>" +
            "    {1}" +
            "    <div class='form-item_validation_wrapper {2}'>" +
            "        <div class='form-item_answer'>" +
            "            {3}{4}{5}" +
            "        </div>" +
            "        <div class='form-item_validation'>{6}</div>" +
            "    </div>" +
            "</div>"

        Dim label = self.CustomLabelFor(expression, clazz:=clazzLabel, id:=idLabel)
        Dim form = self.CustomTextBoxFor(expression, clazz:=clazz, id:=id, isDisabled:=isDisabled, placeholder:=placeholder)

        Dim ddlMenu = self.CustomDropDownListFor(expressionDDL, selectList, Nothing, clazz:=clazz, id:=ddlId)

        Dim validation = New MvcHtmlString("")
        If isValidation Then
            validation = self.CustomValidationMessageFor(expression, clazz:=clazzValidation, id:=idValidation)
        End If

        Dim build = String.Format(base, idParent, label, clazzInputWrapp, startString, form, ddlMenu, validation)

        Return New MvcHtmlString(build)
    End Function

    <Extension()>
    Public Function ComponentDropDownListAndStatusInsideFor(Of TModel, TProperty)(self As HtmlHelper(Of TModel),
                                                                          expression As Expression(Of Func(Of TModel, TProperty)),
                                                                          selectList As List(Of CustomSelectListItem),
                                                                          statusInfoList As List(Of StatusInfo),
                                                                          Optional id As String = "",
                                                                          Optional optionlLabel As String = "選択してください。",
                                                                          Optional label As String = "") As MvcHtmlString

        Dim name = GetName(expression)
        Dim modelId = GetId(name)
        Dim tmp = GetPropertyValue(self.ViewData.Model, expression)
        Dim value = If(IsNothing(tmp), String.Empty, tmp.ToString())
        Dim base = "" +
                        "<div class='form-item custom-select'>" +
                        "    <div class='selected-option'>{0}</div>" +
                        "    <input type='hidden' id='{1}' name='{2}'/>" +
                        "    <div class='dropdown-icon'><i class='fas fa-chevron-down'></i></div>" +
                        "    <div class='options-container'>" +
                        "    {3}" +
                        "    </div>" +
                        "</div>"

        Dim selectedOption As New StringBuilder()
        Dim selectedItem = selectList.FirstOrDefault(Function(f) f.Value = value)
        If selectedItem IsNot Nothing Then
            Dim statusInfo = If(statusInfoList.FirstOrDefault(Function(x) x.Id = selectedItem.Status), New StatusInfo())

            selectedOption.AppendLine($"<span Class='status-option-inside {statusInfo.BackgroundColor}'>{statusInfo.Text}</span>")
            selectedOption.AppendLine($"<span>{selectedItem.Text}</span>")
        Else

            If optionlLabel Is Nothing Then
                Dim statusInfo = If(statusInfoList.FirstOrDefault(Function(x) x.Id = selectList(0).Status), New StatusInfo())

                selectedOption.AppendLine($"<span Class='status-option-inside {statusInfo.BackgroundColor}'>{statusInfo.Text}</span>")
                selectedOption.AppendLine($"<span>{selectList(0).Text}</span>")
                selectedOption.AppendLine($"<span style='line-height: 26px'>{optionlLabel}</span>")
            End If
        End If


        Dim options As New StringBuilder()
        If optionlLabel IsNot Nothing Then
            options.AppendLine("<div class='custom-option'>")
            options.AppendLine($"<span style='line-height: 26px'>{optionlLabel}</span>")
            options.AppendLine("</div>")
        End If

        For i As Integer = 0 To selectList.Count - 1
            Dim statusInfo = If(statusInfoList.FirstOrDefault(Function(x) x.Id = selectList(i).Status), New StatusInfo())

            options.AppendLine($"<div class='custom-option' data-value='{selectList(i).Value}'>")
            options.AppendLine($"<span Class='status-option-inside {statusInfo.BackgroundColor}'>{statusInfo.Text}</span>")
            options.AppendLine($"<span>{selectList(i).Text}</span>")
            options.AppendLine("</div>")
        Next

        Dim build = String.Format(base, selectedOption.ToString(), If(String.IsNullOrEmpty(id), modelId, id), name, options.ToString())

        Return New MvcHtmlString(build)
    End Function

    Private Function GetId(name As String) As Object
        Return name.Replace(".[", "_").Replace("].", "_").Replace("[", "_").Replace("]", "_")
    End Function

    Private Function GetName(Of TModel, TProperty)(expression As Expression(Of Func(Of TModel, TProperty))) As String
        Dim param = expression.ToString().Split({"=>"}, StringSplitOptions.None)(0).Trim()
        Dim expressCollection = expression.ToString().Split({"=>"}, StringSplitOptions.None)(1).Trim().Split(".")
        Dim pre As String

        If param = expressCollection(0) Then
            pre = String.Join(".", expressCollection.Skip(1))
        Else
            pre = expression.ToString().Split({"=>"}, StringSplitOptions.None)(1).Trim().Split({".Model."}, StringSplitOptions.None)(1)
        End If

        Return pre.Replace("(", "[").Replace(")", "]").Replace(".get_Item", "")
    End Function

    Public Function GetPropertyValue(Of TModel, TProperty)(model As TModel, expression As Expression(Of Func(Of TModel, TProperty))) As TProperty
        Dim func As Func(Of TModel, TProperty) = expression.Compile()
        Return func(model)
    End Function

    <Extension()>
    Public Function IconCustomActionLink(self As UrlHelper,
                 iconElement As HtmlString,
                 action As String,
                 controller As String,
                 Optional options As Object = Nothing,
                 Optional id As String = "",
                 Optional clazz As String = "") As MvcHtmlString

        Dim base = "<a href='{1}' id='{2}' class='{3}'>{0}</a>"

        Dim build = String.Format(base, iconElement, self.Action(action, controller, options), id, clazz)

        Return New MvcHtmlString(build)
    End Function
End Module

