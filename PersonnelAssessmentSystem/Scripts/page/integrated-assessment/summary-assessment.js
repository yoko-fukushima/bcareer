function createAllChart(allLists) {
    function createChart(chartId, chartData) {
        const ctx = document.getElementById(chartId).getContext('2d');

        if (window[chartId] instanceof Chart) {
            window[chartId].destroy();
        }

        const chart = new Chart(ctx, {
            type: 'radar',
            data: {
                labels: chartData.labels,
                datasets: chartData.datasets
            },
            options: {
                scales: {
                    r: {
                        beginAtZero: true,
                        min: 0,
                        max: chartData.maxValue,
                    }
                },
                layout: {
                    padding: {
                        bottom: 30
                    }
                }
            }
        });

        window[chartId] = chart;
    }
    if (allLists.competencyData
        && allLists.competencyData.datasets.length > 0 &&
        allLists.coreData && allLists.coreData.datasets.length > 0 &&
        allLists.skillMapData && allLists.skillMapData.datasets.length > 0) {
        createChart('summary-chart-competency', allLists.competencyData);
        createChart('summary-chart-core', allLists.coreData);
        createChart('summary-chart-skillmap', allLists.skillMapData);
    } else {
        if (window['summary-chart-competency'] instanceof Chart) {
            window['summary-chart-competency'].destroy();
        }
        if (window['summary-chart-core'] instanceof Chart) {
            window['summary-chart-core'].destroy();
        }
        if (window['summary-chart-skillmap'] instanceof Chart) {
            window['summary-chart-skillmap'].destroy();
        }
    }
}

$(document).ready(function () {
    let year = $("span.title-summary-header-year")
    let goalOneTime = $("div.body-summary-goal-first")
    let goalOneValue = $("div.body-summary-goal-first p.summary-first-value")
    let competency = $("h4.summary-competency-value")
    let coreValue = $("h4.summary-core-value")
    let final = $("p.body-summary-final")
    let skillMap = $("h4.summary-skillmap-value")
    let stage = $("td.summary-stage-value-header")
    let position = $("td.summary-position-value-header")
    let depart = $("td.summary-depart-value-header")
    let goalTwoTime = $("div.body-summary-goal-second")
    let goalFirst = $("div.body-summary-goal-second div p.summary-first-value")
    let goalSecond = $("div.body-summary-goal-second div p.summary-second-value")

    $('.selected-row-summary').click(function () {
        $('tr').css('background-color', '');
        $('td').css('background-color', '');
        let tr = $(this).closest('tr');
        let targetTd = tr.find('td.table-td-year').first();
        let currentYear = 0;
        let listCurrentYear = [];
        tr.css('background-color', '#ffea98');
        if (targetTd.length === 0) {
            tr.prevAll().each(function () {
                let prevTr = $(this);
                let prevTd = prevTr.find('td.table-td-year');
                if (prevTd.attr('rowspan')) {
                    targetTd = prevTd;
                    return false;
                }
            });
        }
        if (targetTd.length > 0) {
            currentYear = parseInt(targetTd.text());
            targetTd.css('background-color', '#ffea98');
        }

        tr.find('input[type="hidden"]').each(function () {
            let cellData = {
                text: $(this).val(),
                class: $(this).attr('id'),
            };
            listCurrentYear.push(cellData);
        });

        tr.find('td').each(function () {
            let cellData = {
                text: $(this).text(),
                class: $(this).attr('class'),
            };
            listCurrentYear.push(cellData);
        });

        let nextTr = tr.next();
        let prevTr = tr;
        while (nextTr.length > 0) {
            let nextTd = nextTr.find('td.table-td-year').first();

            if (nextTd.length > 0) {
                break;
            }

            tr.find('td').each(function () {
                let cellData = {
                    text: $(this).text(),
                    class: $(this).attr('class'),
                };
                listCurrentYear.push(cellData);
            });
            prevTr = nextTr;
            nextTr = nextTr.next();
        }

        $.each(listCurrentYear, function (index, item) {
            if (item.class == "summary-year-value") {
                year.text(`${item.text}年`);
                currentYear = parseInt(item.text)
            } else if (item.class == "summary-stage-value") {
                stage.text(item.text);
            } else if (item.class == "summary-position-value") {
                position.text(item.text);
            } else if (item.class == "summary-depart-value") {
                depart.text(item.text);
            } else if (item.class == "summary-first-value") {
                goalFirst.text(item.text);
            } else if (item.class == "summary-second-value") {
                goalSecond.text(item.text);
                goalOneValue.text(item.text);
            } else if (item.class == "summary-competency-value") {
                competency.text(item.text);
            } else if (item.class == "summary-core-value") {
                coreValue.text(item.text);
            } else if (item.class == "summary-skillmap-value") {
                skillMap.text(item.text);
            } else if (item.class == "summary-final-value") {
                final.text(item.text);
            }
            if (item.class == "summary-time-eval") {
                if (item.text == "1") {
                    goalOneTime.removeClass('body-summary-goal-hidden')
                    goalTwoTime.addClass('body-summary-goal-hidden')
                } else {
                    goalTwoTime.removeClass('body-summary-goal-hidden')
                    goalOneTime.addClass('body-summary-goal-hidden')
                }
            }
        });

        let allData = [];
        prevTr.nextAll().find('input[type="hidden"]').each(function () {
            let cellData = {
                text: $(this).val(),
                class: $(this).attr('id'),
            };
            allData.push(cellData);
        });

        prevTr.nextAll().find('td').each(function () {
            let cellData = {
                text: $(this).text(),
                class: $(this).attr('class'),
            };
            allData.push(cellData);
        });

        let listYear1 = [];
        let listYear2 = [];
        let yearPast = null;
        for (const element of allData) {
            let cell = element;

            if (cell.class === "summary-year-value" || cell.class === "table-td-year") {
                let year = parseInt(cell.text);

                if (year === currentYear - 1) {
                    yearPast = year;
                } else if (year === currentYear - 2) {
                    yearPast = year;
                } else if (year === currentYear - 3) {
                    break;
                }
            }

            if (yearPast === currentYear - 1) {
                listYear1.push(cell);
            } else if (yearPast === currentYear - 2) {
                listYear2.push(cell);
            }
        }

        let hasInvalidValue = listYear1.some(item => item.class === 'summary-final-value' && item.text === '-');

        if (hasInvalidValue) {
            listYear1 = [];
        }

        hasInvalidValue = listYear2.some(item => item.class === 'summary-final-value' && item.text === '-');
        if (hasInvalidValue) {
            listYear2 = [];
        }

        hasInvalidValue = listCurrentYear.some(item => item.class === 'summary-final-value' && item.text === '-');
        if (hasInvalidValue) {
            listCurrentYear = [];
        }

        let labelCompetencyY0 = [];
        let labelCompetencyY1 = [];
        let labelCompetencyY2 = [];
        let dataCompetencyY0 = [];
        let dataCompetencyY1 = [];
        let dataCompetencyY2 = [];
        let labelCoreY0 = [];
        let labelCoreY1 = [];
        let labelCoreY2 = [];
        let dataCoreY0 = [];
        let dataCoreY1 = [];
        let dataCoreY2 = [];
        let labelSkillMapY0 = [];
        let labelSkillMapY1 = [];
        let labelSkillMapY2 = [];
        let dataSkillMapY0 = [];
        let dataSkillMapY1 = [];
        let dataSkillMapY2 = [];
        if (listYear1.length > 0) {
            for (const element of listYear1) {
                let cell = element;
                if (cell.class === "summary-chart-comprank" && cell.text) {
                    dataCompetencyY1 = cell.text.split(',').map(Number);
                } else if (cell.class === "summary-chart-compname" && cell.text) {
                    labelCompetencyY1 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corerank" && cell.text) {
                    dataCoreY1 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corename" && cell.text) {
                    labelCoreY1 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-rank" && cell.text) {
                    dataSkillMapY1 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-name" && cell.text) {
                    labelSkillMapY1 = cell.text.split(',');
                }
            }
        }
        if (listYear2.length > 0) {
            for (const element of listYear2) {
                let cell = element;
                if (cell.class === "summary-chart-comprank" && cell.text) {
                    dataCompetencyY2 = cell.text.split(',').map(Number);
                } else if (cell.class === "summary-chart-compname" && cell.text) {
                    labelCompetencyY2 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corerank" && cell.text) {
                    dataCoreY2 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corename" && cell.text) {
                    labelCoreY2 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-rank" && cell.text) {
                    dataSkillMapY2 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-name" && cell.text) {
                    labelSkillMapY2 = cell.text.split(',');
                }
            }
        }
        if (listCurrentYear.length > 0) {
            for (const element of listCurrentYear) {
                let cell = element;
                if (cell.class === "summary-chart-comprank" && cell.text) {
                    dataCompetencyY0 = cell.text.split(',').map(Number);
                } else if (cell.class === "summary-chart-compname" && cell.text) {
                    labelCompetencyY0 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corerank" && cell.text) {
                    dataCoreY0 = cell.text.split(',');
                } else if (cell.class === "summary-chart-corename" && cell.text) {
                    labelCoreY0 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-rank" && cell.text) {
                    dataSkillMapY0 = cell.text.split(',');
                } else if (cell.class === "summary-chart-skillmap-name" && cell.text) {
                    labelSkillMapY0 = cell.text.split(',');
                }
            }
        }

        let allCompetencyLabels = [...new Set([...labelCompetencyY0, ...labelCompetencyY1, ...labelCompetencyY2])];
        let allCoreLabels = [...new Set([...labelCoreY0, ...labelCoreY1, ...labelCoreY2])];
        let allSkillMapLabels = [...new Set([...labelSkillMapY0, ...labelSkillMapY1, ...labelSkillMapY2])];

        function getDataForLabels(allLabels, yearLabels, yearData) {
            let result = new Array(allLabels.length).fill(null);
            yearLabels.forEach((yearLabel, index) => {
                let labelIndex = allLabels.indexOf(yearLabel);

                if (labelIndex !== -1) {
                    result[labelIndex] = yearData[index];
                }
            });

            return result;
        }

        let competencyDataY0 = getDataForLabels(allCompetencyLabels, labelCompetencyY0, dataCompetencyY0);
        let competencyDataY1 = getDataForLabels(allCompetencyLabels, labelCompetencyY1, dataCompetencyY1);
        let competencyDataY2 = getDataForLabels(allCompetencyLabels, labelCompetencyY2, dataCompetencyY2);

        let coreDataY0 = getDataForLabels(allCoreLabels, labelCoreY0, dataCoreY0);
        let coreDataY1 = getDataForLabels(allCoreLabels, labelCoreY1, dataCoreY1);
        let coreDataY2 = getDataForLabels(allCoreLabels, labelCoreY2, dataCoreY2);

        let skillMapDataY0 = getDataForLabels(allSkillMapLabels, labelSkillMapY0, dataSkillMapY0);
        let skillMapDataY1 = getDataForLabels(allSkillMapLabels, labelSkillMapY1, dataSkillMapY1);
        let skillMapDataY2 = getDataForLabels(allSkillMapLabels, labelSkillMapY2, dataSkillMapY2);

        let maxCompetencyValue = Math.max(
            ...(competencyDataY0 || []),
            ...(competencyDataY1 || []),
            ...(competencyDataY2 || [])
        );

        let maxCoreValue = Math.max(
            ...(coreDataY0 || []),
            ...(coreDataY1 || []),
            ...(coreDataY2 || [])
        );

        let maxSkillMap = Math.max(
            ...(dataSkillMapY0 || []),
            ...(dataSkillMapY1 || []),
            ...(dataSkillMapY2 || [])
        );

        let allLists = {
            competencyData: {
                labels: allCompetencyLabels,
                datasets: [
                    {
                        label: currentYear,
                        data: competencyDataY0,
                        backgroundColor: 'rgb(165, 165, 165, 0.2)',
                        borderColor: 'rgb(165, 165, 165)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(165, 165, 165)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 1,
                        data: competencyDataY1,
                        backgroundColor: 'rgb(237, 125, 49, 0.2)',
                        borderColor: 'rgb(237, 125, 49)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(237, 125, 49)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 2,
                        data: competencyDataY2,
                        backgroundColor: 'rgb(68, 114, 196, 0.2)',
                        borderColor: 'rgb(68, 114, 196)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(68, 114, 196)',
                        pointBorderColor: '#fff'
                    }
                ],
                maxValue: maxCompetencyValue + 0.5
            },
            coreData: {
                labels: allCoreLabels,
                datasets: [
                    {
                        label: currentYear,
                        data: coreDataY0,
                        backgroundColor: 'rgb(165, 165, 165, 0.2)',
                        borderColor: 'rgb(165, 165, 165)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(165, 165, 165)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 1,
                        data: coreDataY1,
                        backgroundColor: 'rgb(237, 125, 49, 0.2)',
                        borderColor: 'rgb(237, 125, 49)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(237, 125, 49)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 2,
                        data: coreDataY2,
                        backgroundColor: 'rgb(68, 114, 196, 0.2)',
                        borderColor: 'rgb(68, 114, 196)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(68, 114, 196)',
                        pointBorderColor: '#fff'
                    }
                ],
                maxValue: maxCoreValue + 0.5
            },
            skillMapData: {
                labels: allSkillMapLabels,
                datasets: [
                    {
                        label: currentYear,
                        data: skillMapDataY0,
                        backgroundColor: 'rgb(165, 165, 165, 0.2)',
                        borderColor: 'rgb(165, 165, 165)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(165, 165, 165)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 1,
                        data: skillMapDataY1,
                        backgroundColor: 'rgb(237, 125, 49, 0.2)',
                        borderColor: 'rgb(237, 125, 49)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(237, 125, 49)',
                        pointBorderColor: '#fff'
                    },
                    {
                        label: currentYear - 2,
                        data: skillMapDataY2,
                        backgroundColor: 'rgb(68, 114, 196, 0.2)',
                        borderColor: 'rgb(68, 114, 196)',
                        borderWidth: 2,
                        pointBackgroundColor: 'rgb(68, 114, 196)',
                        pointBorderColor: '#fff'
                    }
                ],
                maxValue: maxSkillMap + 0.5
            }
        };

        allLists.competencyData.datasets = allLists.competencyData.datasets.filter(item => item.data.length > 0);
        allLists.coreData.datasets = allLists.coreData.datasets.filter(item => item.data.length > 0);
        allLists.skillMapData.datasets = allLists.skillMapData.datasets.filter(item => item.data.length > 0);
        createAllChart(allLists);
    });
});
