
export function formatedDate(date: Date){
    var day = date.getDate().toString().length == 2 ? date.getDate().toString() : '0' + date.getDate();
    var monthIndex = date.getMonth() + 1;
    var month = monthIndex.toString().length == 2 ?  monthIndex.toString() : '0' + monthIndex;
    var year = date.getFullYear();
    return day + "-" + month + "-" + year;
}


export function scheduleFormattedDate(date: Date){
    var day = date.getDate().toString().length == 2 ? date.getDate().toString() : '0' + date.getDate();
    var monthIndex = date.getMonth() + 1;
    var month = monthIndex.toString().length == 2 ?  monthIndex.toString() : '0' + monthIndex;
    var year = date.getFullYear();
    return year + "-" + month + "-" + day;
}