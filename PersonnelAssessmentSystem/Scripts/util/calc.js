let calc = {};

calc.roundup100 = function (value) {
    const less100 = value - parseInt(value / 100, 10) * 100;
    let retValue = value - less100;
    retValue = (less100 > 0) ? retValue + 100 : retValue;
    return retValue;
};
