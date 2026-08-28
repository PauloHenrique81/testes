
/*
TODO: For portuguese, find all " .replace(',', '') " instances and switch them to replace period, not comma.
*/

$(document).ready(function () {

    var twentyMinutes = 60 * 20,
        display = $('#sessionEnds');
    startTimer(twentyMinutes, display);


    window.onscroll = function () { showHeaderGncBtn() };

    function showHeaderGncBtn() {
        if (document.body.scrollTop > 50 || document.documentElement.scrollTop > 50) {
            $('#btnGetNextClaimHeader').fadeIn();
        } else {
            $('#btnGetNextClaimHeader').fadeOut();
        }
    }

    ////sample line chart with dummy data
    //var chart = c3.generate({
    //    bindto: '#kpi-linechart',
    //    data: {
    //        columns: [
    //          ['Open Claims', 30, 200, 100, 400, 150, 250, 22, 23, 24, 33, 30, 200, 100, 400, 150, 250, 22, 23, 24, 33, 250, 22, 23, 24, 33, 30, 200, 100, 400, 150, 250, 22, 23, 250, 22, 23, 24, 33, 30, 200, 100, 400, 150, 250, 22, 23, 24, 24, 30, 200, 100, 400, 150, 250, 22, 23, 24, 33],
    //          ['Closed Claims', 50, 20, 10, 40, 250, 22, 23, 24, 33, 30, 200, 100, 400, 150, 250, 22, 23, 24, 15, 25, 122, 123, 214, 133, 50, 20, 10, 40, 15, 25, 122, 123, 214, 133, 50, 20, 10, 40, 15, 250, 22, 23, 24, 33, 30, 200, 100, 400, 150, 250, 22, 23, 24, 25, 122, 123, 214, 133]
    //        ]
    //    }
    //});

//disable denial code and justification code dropdowns until Tech or SYs Denial decision is selected...
    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    denialDropdownlist.enable(false);
    justificationDropdownlist.enable(false);


    checkSavings();
    
    //$('#btnCompleteReview').attr('disabled', true);
});

function togglePanel(panel) {
    $('#' + panel).slideToggle();
    $('#icon-expando-' + panel + '-closed').toggle();
    $('#icon-expando-' + panel + '-opened').toggle();
}

function copyToApproved() {
    setFormChanges(true);
    var billedQuantity = $('#txtQuantBilled').val();
    var billedAmount = $('#txtBilledAmount').val();

    $('#txtQuantityApproved').val(billedQuantity);
    $('#txtApprovedAmount').val(billedAmount);
    var hdnApprovedAmount = $('#txtApprovedAmount').val().replace('$', '').replace(',', '');
    $('#hdnApprovedAmount').val(hdnApprovedAmount);

    $('#txtQuantDenied').val('0');

    checkSavings();
}

function checkSavings() {
    //$('#saved-amount').hide();
    //$('#amountSavedLabel').hide();
    //console.log('checkSavings');
    var billedAmount = $('#txtBilledAmount').val();
    var approvedAmount = $('#txtApprovedAmount').val();
    billedAmount = billedAmount.replace('$', '');
    approvedAmount = approvedAmount.replace('$', '');
    billedAmount = billedAmount.replace(',', '');
    approvedAmount = approvedAmount.replace(',', '');
    billedAmount = parseFloat(billedAmount).toFixed(2);
    approvedAmount = parseFloat(approvedAmount).toFixed(2);

    if (!isNaN(billedAmount) && !isNaN(approvedAmount)) {
        //console.log('true');

        if (billedAmount - approvedAmount > 0) {
            $('#saved-amount').removeClass('btn-danger');
            $('#saved-amount').addClass('btn-success');
        } else if (approvedAmount > billedAmount) {
            $('#saved-amount').removeClass('btn-success');
            $('#saved-amount').addClass('btn-danger');
        } else {
            $('#saved-amount').removeClass('btn-danger');
            $('#saved-amount').removeClass('btn-success');
            $('#saved-amount').addClass('btn-default');
            //$('#txtApprovedAmount').val('');
        }
        $('#saved-amount').html('$' + (parseFloat(billedAmount - approvedAmount).toFixed(2)));
        //$('#amountSavedLabel').show();
    } else {
        //console.log('false');
        //$('#saved-amount').hide();
        //$('#amountSavedLabel').hide();
    }
}

function getNextClaim() {

    $.ajax({
        type: "POST",
        url: "/CTVAMILTest/Home/GetNextClaim",
        cache: false,
        data: JSON.stringify({
            CallingUser: $('#hdnUserName').val(),
            LastClaimDetailID: $('#hdnClaimDetailID').val(),
            ClaimHeaderID: $('#hdnClaimHeaderID').val()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            console.log('response: ' + response);
            OpenClaim(response);
        },
        error: function () {
            alert('An error occurred getting your next claim.');
        }
    });

    
}

function OpenClaim(claimID) {
    //var claimID = $('#txtClaimFind').val();
    //console.log('claimID: ' + claimID);
    $('#hdnClaimDetailID').val(claimID);
    $.ajax({
        //url: '@Url.Action("IndexClaimReview", "Home")',
        url: "/Home/IndexClaimReview",
        data: { 'ClaimID': claimID },
        type: 'GET',
        datatype: 'json',
        success: function (data) {
            //console.log('data.length: ' + data.length);
            if (data.length == 0) {
                openAlert('<strong>Error</strong> - Claim not found.', 'error');

                $('.clear-field').html('');
                $('#btnStatusHistory').hide();

                $('#txtQuantBilled').val('');
                $('#txtQuantityApproved').val('');
                $('#txtBilledAmount').val('');
                $('#txtApprovedAmount').val('');
                //$('#paidAmt').html('');
                //$('#claimStatus').html(data[0].Status);  // <------ Denial dropdown
                $('#txtNotes').val('');
                //} else if ($('#hdnUserID').val() != data[0].AssignedTo) {
                //    openAlert('<strong>Warning</strong> - This claim is not assigned to you.', 'warning');

                //    $('.clear-field').html('');
                //    $('#btnStatusHistory').hide();
                //    $('#txtQuantBilled').val('');
                //    $('#txtQuantityApproved').val('');
                //    $('#txtBilledAmount').val('');
                //    $('#txtApprovedAmount').val('');
                //    //$('#paidAmt').html('');
                //    //$('#claimStatus').html(data[0].Status);  // <------ Denial dropdown
                //    $('#txtNotes').val('');

            } else if (data[0].response != 'ok') {
                openAlert('<strong>Error</strong> - ' + data[0].response, 'error');
                $('.clear-field').html('');
                $('#btnStatusHistory').hide();

                $('#txtQuantBilled').val('');
                $('#txtQuantityApproved').val('');
                $('#txtBilledAmount').val('');
                $('#txtApprovedAmount').val('');
                //$('#paidAmt').html('');
                //$('#claimStatus').html(data[0].Status);  // <------ Denial dropdown
                $('#txtNotes').val('');
            }
            else {
                //disable form inputs if claim is in completed status
                if (data[0].Status == 'Completed') {
                    $('#pnlReview :input').attr('disabled', true);
                } else {
                    $('#pnlReview :input').attr('disabled', false);
                }

                //console.log(JSON.stringify(data));
                if ($('#pnlPerformance').is(':visible')) {
                    togglePanel('pnlPerformance');
                }
                var reviewPanel = $('#pnlReview');
                var reviewVisible = reviewPanel.is(':visible');
                if (!reviewVisible === true) {
                    togglePanel('pnlReview');
                }
                $('#btnStatusHistory').show();

                $('#ClaimNumber').html(data[0].ClaimNumber);
                $('#claimStatus').html(data[0].Status);
                $('#claimDueDateWithColor').html(data[0].DueDateWithColor);
                $('#claimAssignedTo').html(data[0].AssignedToName);
                $('#claimProviderID').html(data[0].ProviderID);
                $('#claimProviderName').html(data[0].ProviderName);
                $('#claimBatch').html(data[0].Batch);
                $('#claimBeneficiaryID').html(data[0].BeneficiaryID);
                $('#claimBeneficiaryName').html(data[0].BeneficiaryName);
                $('#claimRule').html(data[0].Rule);

                $('#claimClaimDenialCode').html(data[0].ClaimDenialCode);
                $('#claimReferralMonth').html(data[0].ReferralMonth);
                $('#claimIdentifier').html(data[0].Identifier);
                $('#claimClaimType').html(data[0].ClaimType);
                $('#claimTreatment').html(data[0].Treatment);
                $('#claimHasAttachment').html(data[0].HasAttachment);
                $('#claimInformedProcedureCode').html(data[0].InformedProcedureCode);
                $('#claimInformedProcedureName').html(data[0].InformedProcedureName);
                $('#claimSisAmilProcedureCode').html(data[0].SisAmilProcedureCode);
                $('#claimSisAmilProcedureName').html(data[0].SisAmilProcedureName);
                $('#claimInitialDenial').html(data[0].InitialDenial);
                $('#claimItemPosition').html(data[0].Position);
                $('#claimPosition').html(data[0].PositionTitle);

                
                $("#SelectDenialList").data('kendoDropDownList').value(data[0].SavedDenialCode)
                $("#SelectDenialJustificationList").data('kendoDropDownList').value(data[0].JustificationID)

                $('#txtQuantBilled').val(data[0].QuantityBilled);
                $('#txtQuantityApproved').val(data[0].QuantityApproved);
                $('#txtBilledAmount').val(data[0].BilledAmount);
                $('#txtApprovedAmount').val(data[0].ApprovedAmount);
                $('#txtPaidAmount').val(data[0].PaidAmount);
                //$('#paidAmt').html(data[0].PaidAmount);
                //$('#claimStatus').html(data[0].Status);  // <------ Denial dropdown
                $('#txtNotes').val(data[0].Comments);

                $('#hdnClaimHeaderID').val(data[0].ClaimHeaderID);
                $('#hdnDecision').val(data[0].Decision);

                switch ($('#hdnDecision').val()) {
                    case 'P':
                        $('#btnPay').addClass('selectedDecision');
                        break;
                    case 'SD':
                        $('#btnSysDeny').addClass('selectedDecision');
                        break;
                    case 'TD':
                        $('#btnTecDeny').addClass('selectedDecision');
                        break;
                    case 'EP':
                        $('#btnPrevPay').addClass('selectedDecision');
                        break;
                    default:
                        $('.btn-decision').removeClass('selectedDecision');
                        break;
                }

                //console.log('ClaimHeaderID: ' + data[0].ClaimHeaderID);

                checkSavings();
                checkFormChanges();

                if ($('#hdnUserID').val() != data[0].AssignedToID) {
                    openAlert('<strong>Warning</strong> - This claim is not assigned to you.', 'warning');
                    $('#rowAssignedTo').show();
                } else {
                    $('#rowAssignedTo').hide();
                }
            }

        },
        error: function () { alert('Open claim failed'); }
    });

}

function onInventoryRowSelected(e) {

    var changes = $('#changes').html();
    //console.log('changes: ' + changes);

    //kendo.ui.progress($('#pnlInventory'), true);
    var row = this.select();

    if (changes) {
        if (confirm("You have unsaved changes. Press OK to continue and lose your changes to this claim, or press Cancel to continue working with this claim.")) {
            //ok
            $('#changes').html('');
            $('.change-message').hide();
            if (row.length > 0) {
                selectedRow = e.sender.select();
                var item = e.sender.dataItem(selectedRow);
                //console.log('item: ' + JSON.stringify(item));

                refreshInventoryGrid();

                OpenClaim(item.ClaimDetailID);
            }
        } else {
            //cancel
        }
    }
    else {
        if (row.length > 0) {
            selectedRow = e.sender.select();
            var item = e.sender.dataItem(selectedRow);
            //console.log('item: ' + JSON.stringify(item));
            OpenClaim(item.ClaimDetailID);
        }
    }
    refreshInventoryGrid();
}

function onShow(e) {
    if (e.sender.getNotifications().length == 1) {
        var element = e.element.parent(),
            eWidth = element.width(),
            eHeight = element.height(),
            wWidth = $(window).width(),
            wHeight = $(window).height(),
            newTop, newLeft;

        newLeft = Math.floor(wWidth / 2 - eWidth / 2);
        newTop = Math.floor(wHeight / 2 - eHeight / 2);

        e.element.parent().css({ top: newTop, left: newLeft });
    }
}

function refreshInventoryGrid() {
    var grid = $("#GridInventory").data("kendoGrid");
    grid.dataSource.read();
    grid.refresh();

}

function openAlert(m, t) {
    $('#alert-message').html(m);
    $('#alertBox').addClass('alert-box-' + t).show();
}

function teamUserSwitch() {
    if ($('#kpiSwitch').is(':checked')) {
        //console.log('checked - user');
        $('#team-kpi-row').hide();
        $('#user-kpi-row').show();
    } else {
        //console.log('not checked - team');
        $('#user-kpi-row').hide();
        $('#team-kpi-row').show();
    }
}

function kpiTypeSelect(e) {
    //console.log("selected index:" + e.indices);
    $('.kpi-charts-donut').hide();
    $('.kpi-btn-bar-' + e.indices).show();

}

function startTimer(duration, display) {
    var timer = duration, minutes, seconds;
    setInterval(function () {
        minutes = parseInt(timer / 60, 10);
        seconds = parseInt(timer % 60, 10);

        minutes = minutes < 10 ? "0" + minutes : minutes;
        seconds = seconds < 10 ? "0" + seconds : seconds;

        display.text(minutes + ":" + seconds);

        if (--timer < 0) {
            timer = duration;
        }
    }, 1000);
}


$('#btnGetNextClaimHeader').click(function () {
    getNextClaim();
});

$('#btnGetNextClaim').click(function () {
    getNextClaim();
});


$('#btnCopyQty').click(function () {
    copyToApproved();
});

$('#btnCopyAmt').click(function () {
    copyToApproved();
});



$('#txtQuantityApproved').change(function () {
    calculateApprovedAmount();
});

function calculateApprovedAmount() {
    var billedQuantity = $('#txtQuantBilled').val();
    var approvedQuantity = $('#txtQuantityApproved').val();
    var billedAmount = $('#txtBilledAmount').val();
    billedAmount = billedAmount.replace('$', '');
    billedAmount = billedAmount.replace(',', '');
    billedAmount = parseFloat(billedAmount).toFixed(2);
    var unitcost = parseFloat(billedAmount / billedQuantity).toFixed(2);
    var approvedAmount = parseFloat(approvedQuantity * unitcost).toFixed(2);
    $('#txtApprovedAmount').val('$' + approvedAmount);
    $('#hdnApprovedAmount').val(approvedAmount);
    var quantDenied = $('#txtQuantityApproved').val() == '' ? '' : billedQuantity - approvedQuantity;
    $('#txtQuantDenied').val(quantDenied);

    if ($('#txtQuantityApproved').val() == '') {
        $('#txtApprovedAmount').val('');
        $('#hdnApprovedAmount').val('');
    }

    checkSavings();
}





$('#btnPay').click(function () {
    setFormChanges(true);
    //$('.btn-decision').attr('disabled', true);
    //$('.btnCopy').attr('disabled', true);
    $('#claimDecision').removeClass('warning-bg');

    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    denialDropdownlist.enable(false);
    justificationDropdownlist.enable(false);

    $('.btn-decision').removeClass('selectedDecision');
    $('#btnPay').addClass('selectedDecision');

    copyToApproved();

    $('#txtQuantDenied').val('0');
    
    $('#txtQuantityApproved').prop('readonly', true);

    $('#hdnDecision').val('P');

    //$('#btnCompleteReview').attr('disabled', false);
});

$('#btnSysDeny').click(function () {
    $('#claimDecision').removeClass('warning-bg');
    //$('.btn-decision').attr('disabled', true);
    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    denialDropdownlist.enable(true);
    justificationDropdownlist.enable(true);
    $('.btn-decision').removeClass('selectedDecision');
    $('#btnSysDeny').addClass('selectedDecision');
    $('#hdnDecision').val('SD');
    //$('#btnCompleteReview').attr('disabled', false);
    $('#txtQuantityApproved').prop('readonly', false);
    setFormChanges(true);
});

$('#btnTecDeny').click(function () {
    $('#claimDecision').removeClass('warning-bg');
    //$('.btn-decision').attr('disabled', true);
    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    denialDropdownlist.enable(true);
    justificationDropdownlist.enable(true);
    $('.btn-decision').removeClass('selectedDecision');
    $('#btnTecDeny').addClass('selectedDecision');
    $('#hdnDecision').val('TD');
    $('#txtQuantityApproved').prop('readonly', false);
    setFormChanges(true);
});

$('#btnPrevPay').click(function () {
    $('#claimDecision').removeClass('warning-bg');
    //$('.btn-decision').attr('disabled', true);
    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    denialDropdownlist.enable(false);
    justificationDropdownlist.enable(false);
    $('.btn-decision').removeClass('selectedDecision');
    $('#btnPrevPay').addClass('selectedDecision');
    $('#hdnDecision').val('EP');
    $('#txtQuantityApproved').prop('readonly', true);
    setFormChanges(true);
});


$('#btnCompleteReview').click(function () {
    $('#hdnStatus').val('2');
    validate('complete');

});

$('#btnSetPended').click(function () {
    $('#hdnStatus').val('14');
    validate('pended');
});

$('#btnSaveGetNext').click(function () {
    $('#hdnStatus').val('14');
    validate('savegetnext');
});

$('#btnClear').click(function () {
    setFormChanges(false);
    $('.btn-decision').attr('disabled', false);
    $('.btn-decision').removeClass('selectedDecision');
    $('.btnCopy').attr('disabled', false);
    $('#txtQuantityApproved').val('').prop('readonly', false);

    $('#txtApprovedAmount').val('');
    $('#hdnApprovedAmount').val('');
    $('#txtQuantDenied').val('');
    $('#saved-amount').html('').removeClass('btn-danger').removeClass('btn-success').addClass('btn-default');
    $('#hdnStatus').val($('#claimStatus').html());
    $('#hdnDecision').val('');


    var denialDropdownlist = $("#SelectDenialList").data("kendoDropDownList");
    denialDropdownlist.enable(true);
    denialDropdownlist.val(0);
    var justificationDropdownlist = $("#SelectDenialJustificationList").data("kendoDropDownList");
    justificationDropdownlist.enable(true);
    justificationDropdownlist.val(0);

    //$('#btnCompleteReview').attr('disabled', true);
});


function validate(e) {
    //$('.clear-bg').removeClass('warning-bg');

    //TODO: Add case for tech denial requiring approved qty be less than billed qty, otherwise it's a "Pay" decision, not a TD.
    switch (e) {
        case 'complete':
            if ($('#hdnDecision').val() == '') {
                //$('#claimDecision').addClass('warning-bg');
                openAlert('<strong>Warning</strong> - You must select a Decision before completing the claim review.', 'warning');
            }
            else if ((($('#hdnDecision').val() == 'SD') || ($('#hdnDecision').val() == 'TD')) && ($("#SelectDenialList").val() == '')) {
                //$("#frmReview > div > div > div > div > table > tbody > tr:nth-child(16) > td.review-field > span").addClass('warning-bg');
                openAlert('<strong>Warning</strong> - You must select a Denial Code before completing the claim review.', 'warning');
            }
            else if ((($('#hdnDecision').val() == 'SD') || ($('#hdnDecision').val() == 'TD')) && ($("#SelectDenialJustificationList").val() == '')) {
                //$("#SelectDenialJustificationList").addClass('warning-bg');
                openAlert('<strong>Warning</strong> - You must select a Justification Code before completing the claim review.', 'warning');
            }
            else {
                //console.log('going to update...');
                update('complete');
            }
            break;
        case 'pended': //any validation needed here?
            update('pended');
            break;

        case 'savegetnext': //any validation needed here?
            update('pendgnc');
            break;

        //default:

    }
}

function update(s) {
    //TODO: Handle when this is null:
    var denialCode = $("#SelectDenialList").data('kendoDropDownList').value();

    $.ajax({
        type: "POST",
        url: "/CTVAMILTest/Home/UpdateClaim",
        cache: false,
        data: JSON.stringify({
            CallingUser: $('#hdnUserName').val(),
            ClaimDetailID: $('#hdnClaimDetailID').val(),
            AssignedTo: $('#hdnUserID').val(),
            ApprovedAmount: $('#hdnApprovedAmount').val(),
            QuantityApproved: $('#txtQuantityApproved').val(),
            Decision: $('#hdnDecision').val(),
            Comments: $('#txtNotes').val(),
            LineStatus: $('#hdnStatus').val(),
            SystemDenial: $('#hdnDecision').val() == 'SD' ? denialCode : 0,
            TechnicalDenial: $('#hdnDecision').val() == 'TD' ? denialCode : 0,
            ClinicalIndication: $('#txtClinicalIndication').val(),
            JustificationID: $("#SelectDenialJustificationList").data('kendoDropDownList').value()
        }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            //console.log('response: ' + response);
            afterUpdate(response, s);
        },
        error: function (response) {
            afterUpdate(response, s);
        }
    });

}

function afterUpdate(response,status) {
    if (response == 'OK') {
        setFormChanges(false);
        switch (status) {
            case 'complete':
                if (confirm("This claim has been completed. Click OK to continue and get your next claim, or Cancel to return to your inventory.")) {
                    //ok
                    refreshInventoryGrid();
                    getNextClaim();
                } else {
                    //cancel
                    refreshInventoryGrid();

                    if ($('#pnlReview').is(':visible')) {
                        togglePanel('pnlReview');
                    }
                    var inventoryPanel = $('#pnlInventory');
                    var inventoryVisible = inventoryPanel.is(':visible');
                    if (!inventoryVisible === true) {
                        togglePanel('pnlInventory');
                    }
                }
                break;
            case 'pended':
                refreshInventoryGrid();
                if ($('#pnlReview').is(':visible')) {
                    togglePanel('pnlReview');
                }
                var inventoryPanel = $('#pnlInventory');
                var inventoryVisible = inventoryPanel.is(':visible');
                if (!inventoryVisible === true) {
                    togglePanel('pnlInventory');
                }
                alert('Claim saved successfully.');
                break;
            case 'pendgnc':
                refreshInventoryGrid();
                alert('Claim saved successfully.');
                getNextClaim();
                break;
        }
    } else { //response == something other than "OK"
        alert('Claim not saved: ' + response);
    }
}

/*

TODO: 
- Change all 'openAlert' alerts to js alerts, for now.
- Remove all "unsaved changes" alerts when claim is completed or saved.
- When saved to pending, stay on saved claim rather than prompt user to GNC or goto inventory.

*/



function openAlert(m, t) {
    $('#alert-message').html(m);
    $('#alertBox').addClass('alert-box-' + t).show();
}


var $form = $('#frmReview'),
    origForm, newForm;

function checkFormChanges() {
    //$form = $('#frmReview'),
    origForm = $form.serialize();
    //console.log('getFormElements: ' + JSON.stringify(origForm));
}

function setFormChanges(b) {
    $('.change-message').toggle(b);
    $('#changes').html(b);
}

$('#frmReview :input').on('change input', function () {
//$('#frmReview').on('change', function () {
    newForm = $form.serialize();
    //console.log('change made...');
    //console.log('origForm: ' + JSON.stringify(origForm));
    //console.log('newform: ' + JSON.stringify(newForm));
    $('.change-message').toggle(newForm !== origForm);
    $('#changes').html(newForm !== origForm);
});


