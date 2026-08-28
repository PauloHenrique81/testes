    //donut charts
    $(document).ready(function () {

        var _threshold = $('#hdnThreshold').val();

        kpiCardsTeam();
        kpiDonutRuleClaimsTeam();
        kpiDonutRuleDollarsTeam();
        kpiDonutStatusClaimsTeam();
        kpiDonutStatusDollarsTeam();  
        kpiDonutExpDateClaimsTeam();
        kpiDonutExpDateDollarsTeam();

        setDonutTitles();
        //setKpi(0);


        var kpiUserID = $('#hdnUserID').val() != null ? $('#hdnUserID').val() : 0;
        //console.log('kpiUserID: ' + kpiUserID);

        function kpiCardsTeam() {
            //kpi-cards-team
            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiCardsDatapoints",
                cache: false,
                //data: '{ "userid": ' + kpiUserID + ' }',
                data: '{ "userid": 0 }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //console.log(JSON.stringify(response));
                    $('#kpi-label-total-claims').html(response[0].TotalActiveClaimsFMT);
                    $('#kpi-label-total-dollars').html(response[0].DollarsTotalActiveClaimsFMT);
                    $('#kpi-total-claims-assigned').html(response[0].TotalActiveAssignedFMT);
                    $('#kpi-total-claims-unassigned').html(response[0].TotalActiveUnassignedFMT);
                    $('#kpi-total-dollars-assigned').html(response[0].DollarsTotalActiveAssignedClaimsFMT);
                    $('#kpi-total-dollars-unassigned').html(response[0].DollarsTotalActiveUnassignedClaimsFMT);
                    $('#kpi-label-my-claims').html(response[0].ActiveAssignedToUserFMT);
                    $('#kpi-label-my-dollars').html(response[0].DollarsActiveClaimsAssignedToUserFMT);
                },
            });

        }

        function kpiDonutRuleClaimsTeam() {
            //team-claims-rule
            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimCountByRuleByUser",
                //data: {},
                cache: false,
                data: '{ "userid": 0 }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    loadTeamClaimsRuleChart(response);
                },
            });


            function loadTeamClaimsRuleChart(jsondata) {
                //console.log('Team-Claims-Rule: ' + JSON.stringify(jsondata));
                var data = {};
                var rules = [];
                jsondata.forEach(function (e) {
                    rules.push(e.Abbreviation);
                    data[e.Abbreviation] = e.ClaimCount;
                })
                var chart = c3.generate({
                    bindto: '#kpi-donut-chart-claims-team-rule',
                    data: {
                        json: [data],
                        keys: {
                            value: rules,
                        },
                        type: 'donut'
                    },
                    donut: {
                        label: {
                            format: function (value, ratio, id) {
                                return formatToLocale(value, 'en-US');
                            }
                        },
                        title: "..."
                    },
                    tooltip: {
                        format: {
                            name: function (name) { return name; },
                            value: function (value) { return formatToLocale(value, 'en-US') + " claims"; }
                        }
                    },
                });
            }
        }

        function kpiDonutRuleDollarsTeam() {
            //team-dollars-rule
            var tdrUserid = '"userid": 0, ';
            var tdrFormatted = '"formatted": "false" ';

            var tdrDataString = tdrUserid + tdrFormatted;
            //console.log('team-dollars-rule dataString: ' + tdrDataString);

            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimDollarsByRule",
                //data: {},
                cache: false,
                data: '{ ' + tdrDataString + ' }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    loadTeamDollarsRuleChart(response);
                    //console.log('tdr response: ' + JSON.stringify(response));
                },
            });

            function loadTeamDollarsRuleChart(jsondata) {
                //console.log('Team-Dollars-Rule: ' + JSON.stringify(jsondata));
                var data = {};
                var rules = [];
                jsondata.forEach(function (e) {
                    rules.push(e.Abbreviation);
                    data[e.Abbreviation] = e.DollarAmount;
                })
                var chart = c3.generate({
                    bindto: '#kpi-donut-chart-dollars-team-rule',
                    data: {
                        json: [data],
                        keys: {
                            value: rules,
                        },
                        type: 'donut'
                    },
                    donut: {
                        label: {
                            format: function (value, ratio, id) {
                                //return value;
                                return formatCurrencyAbbreviation(value);
                                //return "$" + roundIt((value / 1000), 1) + "k";
                            }
                        },
                        title: "..."
                    },
                    tooltip: {
                        format: {
                            name: function (name) { return name; },
                            //value: function (value) { return formatCurrencyAbbreviation(value) + ' dollars'; }
                            //value: function (value) { return formatToLocale(value, 'pt-BR'); }
                            value: function (value) { return '$' + formatToLocale(value, 'en-US') + '.00'; }
                            //value: function (value) { return d3.format('$')(value); }
                        }
                    },
                });
            }
        }

        function kpiDonutStatusClaimsTeam() {
            //team-claims-status
            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimCountByStatusByUser",
                //data: {},
                cache: false,
                data: '{ "userid": 0 }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    loadTeamClaimsStatusChart(response);
                },
            });

            function loadTeamClaimsStatusChart(jsondata) {
                //console.log('Team-Claims-Status: ' + JSON.stringify(jsondata));
                var data = {};
                var statuses = [];
                jsondata.forEach(function (e) {
                    statuses.push(e.Status);
                    data[e.Status] = e.ClaimCount;
                })
                var chart = c3.generate({
                    bindto: '#kpi-donut-chart-claims-team-status',
                    data: {
                        json: [data],
                        keys: {
                            value: statuses,
                        },
                        type: 'donut'
                    },
                    donut: {
                        label: {
                            format: function (value, ratio, id) {
                                return formatToLocale(value, 'en-US');
                            }
                        },
                        title: "..."
                    },
                    tooltip: {
                        format: {
                            name: function (name) { return name; },
                            value: function (value) { return formatToLocale(value, 'en-US') + " claims"; }
                        }
                    },
                });
            }
        }

        function kpiDonutStatusDollarsTeam() {
            //team-dollars-status
            var tdsUserid = '"userid": 0, ';
            var tdsFormatted = '"formatted": "false" ';
            var tdsDataString = tdsUserid + tdsFormatted;

            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimDollarsByStatus",
                cache: false,
                data: '{ ' + tdsDataString + ' }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //console.log('Team-Dollars-Status: ' + JSON.stringify(response));
                    loadTeamDollarsStatusChart(response); 
                },
            });

            function loadTeamDollarsStatusChart(jsondata) {
                //console.log('Team-Dollars-Status: ' + JSON.stringify(jsondata));
                var data = {};
                var statuses = [];
                jsondata.forEach(function (e) {
                    statuses.push(e.Status);
                    data[e.Status] = e.DollarAmount;
                })
                var chart = c3.generate({
                    bindto: '#kdcdts',
                    data: {
                        json: [data],
                        keys: {
                            value: statuses,
                        },
                        type: 'donut'
                    },
                    donut: {
                        label: {
                            format: function (value, ratio, id) {
                                //return value;
                                return formatCurrencyAbbreviation(value);
                                //return "$" + roundIt((value / 1000), 1) + "k";
                            }
                        },
                        title: "..."
                    },
                    tooltip: {
                        format: {
                            name: function (name) { return name; },
                            //value: function (value) { return formatCurrencyAbbreviation(value) + ' dollars'; }
                            //value: function (value) { return formatToLocale(value, 'pt-BR'); }
                            value: function (value) { return '$' + formatToLocale(value, 'en-US') + '.00'; }
                            //value: function (value) { return d3.format('$')(value); }
                        }
                    },
                });
            }

        }

        function kpiDonutExpDateClaimsTeam() {
            //team-claims-expdate
            var _thresholdDays, _thresholdDate, _greenOutsideThreshold, _yellowInsideThreshold, _orangeDueToday, _redPastDue;
            /*
            ThresholdDays ThresholdDate Green_Outside_Threshold Yellow_Inside_Threshold Orange_Due_Today Red_Past_Due
            ------------- ------------- ----------------------- ----------------------- ---------------- ------------
            10            2019-03-10    1885                    1702                    0                73148            
            */

            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimCountByDueDateByUser",
                cache: false,
                data: '{ "userid": 0 }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    _thresholdDays = response[0].ThresholdDays;
                    _thresholdDate = response[0].ThresholdDate;
                    _greenOutsideThreshold = response[0].Green_Outside_Threshold;
                    _yellowInsideThreshold = response[0].Yellow_Inside_Threshold;
                    _orangeDueToday = response[0].Orange_Due_Today;
                    _redPastDue = response[0].Red_Past_Due;
                    loadTeamClaimsExpDateChart(_thresholdDays, _thresholdDate, _greenOutsideThreshold, _yellowInsideThreshold, _orangeDueToday, _redPastDue);
                },
            });
        }

        function loadTeamClaimsExpDateChart(thresholdDays, thresholdDate, greenOutsideThreshold, yellowInsideThreshold, orangeDueToday, redPastDue) {
            var donutchart2 = c3.generate({
                bindto: '#kpi-donut-chart-claims-team-expdate',
                data: {
                    columns: [
                        ['Due more than ' + thresholdDays + ' days from now.', 'Green', greenOutsideThreshold],
                        ['Due within ' + thresholdDays + ' days.', 'Yellow', yellowInsideThreshold],
                        ['Due Today', 'Orange', orangeDueToday],
                        ['Past Due', 'Red', redPastDue],
                    ],
                    type: 'donut',
                    //onclick: function (d, i) { console.log("onclick", d, i); }//,
                    //onmouseover: function (d, i) { console.log("onmouseover", d, i); },
                    //onmouseout: function (d, i) { console.log("onmouseout", d, i); }
                },
                color: {
                    pattern: ['#2ca02c', '#e6e600', '#ff7f0e', '#d62728']
                },
                donut: {
                    label: {
                        format: function (value, ratio, id) {
                            return value;
                            //return "$" + roundIt((value / 1000), 1) + "k";
                            //return "$" + roundIt(Math.round(value / 1000), 1) + "k";
                            //return d3.format('$')(value/1000)+ "k";
                        }
                    },
                    title: "..."
                },
                tooltip: {
                    format: {
                        //title: function (id) { return id; },
                        name: function (name) { return name; },
                        value: function (value) { return value; }
                        //value: function (value) { return d3.format('$')(value); }
                        //name: function (name, ratio, id, index) { return id.split(' ').pop(); },
                        //value: function (value, ratio, id) { return ratio.toFixed(2) + "%";}
                    }
                }
            });
        }

        function kpiDonutExpDateDollarsTeam() {
            //team-dollars-expdate
            var _thresholdDays, _thresholdDate, _greenOutsideThreshold, _yellowInsideThreshold, _orangeDueToday, _redPastDue;
/*
ThresholdDays ThresholdDate Green_Outside_Threshold                 Yellow_Inside_Threshold                 Orange_Due_Today                        Red_Past_Due
------------- ------------- --------------------------------------- --------------------------------------- --------------------------------------- ---------------------------------------
10            2019-03-11    172688.37                               254026.09                               97609.47                                19383794.42
Warning: Null value is eliminated by an aggregate or other SET operation.
*/
            var tdddUserid = '"userid": 0, ';
            var tdddFormatted = '"formatted": "false" ';
            var tdddDataString = tdddUserid + tdddFormatted;

            $.ajax({
                type: "POST",
                url: "/CTVAMILTest/Home/IndexKpiClaimDollarsByDueDate",
                cache: false,
                data: '{ ' + tdddDataString + ' }',
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    _thresholdDays = response[0].ThresholdDays;
                    _thresholdDate = response[0].ThresholdDate;
                    _greenOutsideThreshold = response[0].Green_Outside_Threshold;
                    _yellowInsideThreshold = response[0].Yellow_Inside_Threshold;
                    _orangeDueToday = response[0].Orange_Due_Today;
                    _redPastDue = response[0].Red_Past_Due;
                    loadTeamDollarsExpDateChart(_thresholdDays, _thresholdDate, _greenOutsideThreshold, _yellowInsideThreshold, _orangeDueToday, _redPastDue);
                },
            });
        }

        function loadTeamDollarsExpDateChart(thresholdDays, thresholdDate, greenOutsideThreshold, yellowInsideThreshold, orangeDueToday, redPastDue) {
            var donutchart2 = c3.generate({
                bindto: '#kpi-donut-chart-dollars-team-expdate',
                data: {
                    columns: [
                        ['Due more than ' + thresholdDays + ' days from now.', 'Green', greenOutsideThreshold],
                        ['Due within ' + thresholdDays + ' days.', 'Yellow', yellowInsideThreshold],
                        ['Due Today', 'Orange', orangeDueToday],
                        ['Past Due', 'Red', redPastDue],
                    ],
                    type: 'donut',
                    //onclick: function (d, i) { console.log("onclick", d, i); }//,
                    //onmouseover: function (d, i) { console.log("onmouseover", d, i); },
                    //onmouseout: function (d, i) { console.log("onmouseout", d, i); }
                },
                color: {
                    pattern: ['#2ca02c', '#e6e600', '#ff7f0e', '#d62728']
                },
                donut: {
                    label: {
                        format: function (value, ratio, id) {
                            return formatCurrencyAbbreviation(value);
                            //return "$" + roundIt((value / 1000), 1) + "k";
                            //return "$" + roundIt(Math.round(value / 1000), 1) + "k";
                            //return d3.format('$')(value/1000)+ "k";
                        }
                    },
                    title: "..."
                },
                tooltip: {
                    format: {
                        //title: function (id) { return id; },
                        name: function (name) { return name; },
                        //value: function (value) { return value; }
                        value: function (value) { return d3.format('$')(value); }
                        //name: function (name, ratio, id, index) { return id.split(' ').pop(); },
                        //value: function (value, ratio, id) { return ratio.toFixed(2) + "%";}
                    }
                }
            });

        }

        //team-claims-priority on hold
        //team-dollars-priority on hold


        //var kpiUserID = $('#hdnUserID').val() != null ? $('#hdnUserID').val() : 0;
        //console.log('kpiUserID: ' + kpiUserID);

        //function kpiCardsUser() {
        //    //kpi-cards-user
        //    $.ajax({
        //        type: "POST",
        //        url: "/CTVAMILTest/Home/IndexKpiCardsDatapoints",
        //        cache: false,
        //        data: '{ "userid": ' + kpiUserID + ' }',
        //        contentType: "application/json; charset=utf-8",
        //        dataType: "json",
        //        success: function (response) {
        //            $('#kpi-label-my-claims').html(response[0].ActiveAssignedToUserFMT);
        //            $('#kpi-label-my-dollars').html(response[0].DollarsActiveClaimsAssignedToUserFMT);
        //            //$('#kpi-total-claims-assigned').html(response[0].TotalActiveAssignedFMT);
        //            //$('#kpi-total-claims-unassigned').html(response[0].TotalActiveUnassignedFMT);
        //            //$('#kpi-total-dollars-assigned').html(response[0].DollarsTotalActiveAssignedClaimsFMT);
        //            //$('#kpi-total-dollars-unassigned').html(response[0].DollarsTotalActiveUnassignedClaimsFMT);
        //        },
        //    });
        //}

        function kpiDonutRuleClaimsUser() {
            //user-claims-rule

        }

        function kpiDonutRuleDollarsUser() {
            //user-dollars-status

        }

        function kpiDonutStatusClaimsUser() {
            //user-claims-rule

        }

        function kpiDonutStatusDollarsUser() {
            //user-dollars-status

        }

        function kpiDonutExpDateClaimsUser() {
            //user-claims-expdate

        }

        function kpiDonutExpDateDollarsUser() {
            //user-dollars-expdate

        }


        //user-claims-priority on hold
        //user-dollars-priority on hold


    });

    function setDonutTitles() {
        setTimeout(donutTitles, 5000);
    }
    function donutTitles() {
        try {
            var totalClaims = ('#kpi-label-total-claims') ? $('#kpi-label-total-claims').text() : '---';
            if ($('#kpi-donut-chart-claims-team-rule').length) {
                d3.select('#kpi-donut-chart-claims-team-rule .c3-chart-arcs-title').node().innerHTML = totalClaims;
            }
            if ($('#kpi-donut-chart-claims-team-status').length) {
                d3.select('#kpi-donut-chart-claims-team-status .c3-chart-arcs-title').node().innerHTML = totalClaims;
            }
            if ($('#kpi-donut-chart-claims-team-expdate').length) {
                d3.select('#kpi-donut-chart-claims-team-expdate .c3-chart-arcs-title').node().innerHTML = totalClaims;
            }

            var totalDollars = $('#kpi-label-total-dollars').text();
            if ($('#kpi-donut-chart-dollars-team-rule').length) {
                d3.select('#kpi-donut-chart-dollars-team-rule .c3-chart-arcs-title').node().innerHTML = totalDollars;
            }
            if ($('#kdcdts').length) {
                d3.select('#kdcdts .c3-chart-arcs-title').node().innerHTML = totalDollars;
            }
            if ($('#kpi-donut-chart-dollars-team-expdate').length) {
                d3.select('#kpi-donut-chart-dollars-team-expdate .c3-chart-arcs-title').node().innerHTML = totalDollars;
            }

        } catch (e) {
            //console.log(e.message);
        }
        setKpi(0);
        $('.loading').fadeOut();
    }

    function setKpi(e) {
        $('.kpi-charts-donut').hide();
        $('.kpi-btn-bar-' + e).show();
    }


    function roundIt(value, precision) {
        var multiplier = Math.pow(10, precision || 0);
        return Math.round(value * multiplier) / multiplier;
    }

    function formatCurrencyAbbreviation(value) {
        var response = '';
        //en-US format...
        if (value >= 1000000000) {
            response = '$' + (value / 1000000000).toFixed(1) + 'B';
        } else if (value >= 1000000 && value < 1000000000) {
            response = '$' + (value / 1000000).toFixed(1) + 'M';
        } else if (value >= 1000 && value < 1000000) {
            response = '$' + (value / 1000).toFixed(1) + 'k';
        } else {
            response = '$' + value;
        }
        return response;
    }

    function formatToLocale(value, locale) {
        return value.toLocaleString(locale);
    }

