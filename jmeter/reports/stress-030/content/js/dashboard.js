/*
   Licensed to the Apache Software Foundation (ASF) under one or more
   contributor license agreements.  See the NOTICE file distributed with
   this work for additional information regarding copyright ownership.
   The ASF licenses this file to You under the Apache License, Version 2.0
   (the "License"); you may not use this file except in compliance with
   the License.  You may obtain a copy of the License at

       http://www.apache.org/licenses/LICENSE-2.0

   Unless required by applicable law or agreed to in writing, software
   distributed under the License is distributed on an "AS IS" BASIS,
   WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
   See the License for the specific language governing permissions and
   limitations under the License.
*/
var showControllersOnly = false;
var seriesFilter = "";
var filtersOnlySampleSeries = true;

/*
 * Add header in statistics table to group metrics by category
 * format
 *
 */
function summaryTableHeader(header) {
    var newRow = header.insertRow(-1);
    newRow.className = "tablesorter-no-sort";
    var cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Requests";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 3;
    cell.innerHTML = "Executions";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 7;
    cell.innerHTML = "Response Times (ms)";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 1;
    cell.innerHTML = "Throughput";
    newRow.appendChild(cell);

    cell = document.createElement('th');
    cell.setAttribute("data-sorter", false);
    cell.colSpan = 2;
    cell.innerHTML = "Network (KB/sec)";
    newRow.appendChild(cell);
}

/*
 * Populates the table identified by id parameter with the specified data and
 * format
 *
 */
function createTable(table, info, formatter, defaultSorts, seriesIndex, headerCreator) {
    var tableRef = table[0];

    // Create header and populate it with data.titles array
    var header = tableRef.createTHead();

    // Call callback is available
    if(headerCreator) {
        headerCreator(header);
    }

    var newRow = header.insertRow(-1);
    for (var index = 0; index < info.titles.length; index++) {
        var cell = document.createElement('th');
        cell.innerHTML = info.titles[index];
        newRow.appendChild(cell);
    }

    var tBody;

    // Create overall body if defined
    if(info.overall){
        tBody = document.createElement('tbody');
        tBody.className = "tablesorter-no-sort";
        tableRef.appendChild(tBody);
        var newRow = tBody.insertRow(-1);
        var data = info.overall.data;
        for(var index=0;index < data.length; index++){
            var cell = newRow.insertCell(-1);
            cell.innerHTML = formatter ? formatter(index, data[index]): data[index];
        }
    }

    // Create regular body
    tBody = document.createElement('tbody');
    tableRef.appendChild(tBody);

    var regexp;
    if(seriesFilter) {
        regexp = new RegExp(seriesFilter, 'i');
    }
    // Populate body with data.items array
    for(var index=0; index < info.items.length; index++){
        var item = info.items[index];
        if((!regexp || filtersOnlySampleSeries && !info.supportsControllersDiscrimination || regexp.test(item.data[seriesIndex]))
                &&
                (!showControllersOnly || !info.supportsControllersDiscrimination || item.isController)){
            if(item.data.length > 0) {
                var newRow = tBody.insertRow(-1);
                for(var col=0; col < item.data.length; col++){
                    var cell = newRow.insertCell(-1);
                    cell.innerHTML = formatter ? formatter(col, item.data[col]) : item.data[col];
                }
            }
        }
    }

    // Add support of columns sort
    table.tablesorter({sortList : defaultSorts});
}

$(document).ready(function() {

    // Customize table sorter default options
    $.extend( $.tablesorter.defaults, {
        theme: 'blue',
        cssInfoBlock: "tablesorter-no-sort",
        widthFixed: true,
        widgets: ['zebra']
    });

    var data = {"OkPercent": 100.0, "KoPercent": 0.0};
    var dataset = [
        {
            "label" : "FAIL",
            "data" : data.KoPercent,
            "color" : "#FF6347"
        },
        {
            "label" : "PASS",
            "data" : data.OkPercent,
            "color" : "#9ACD32"
        }];
    $.plot($("#flot-requests-summary"), dataset, {
        series : {
            pie : {
                show : true,
                radius : 1,
                label : {
                    show : true,
                    radius : 3 / 4,
                    formatter : function(label, series) {
                        return '<div style="font-size:8pt;text-align:center;padding:2px;color:white;">'
                            + label
                            + '<br/>'
                            + Math.round10(series.percent, -2)
                            + '%</div>';
                    },
                    background : {
                        opacity : 0.5,
                        color : '#000'
                    }
                }
            }
        },
        legend : {
            show : true
        }
    });

    // Creates APDEX table
    createTable($("#apdexTable"), {"supportsControllersDiscrimination": true, "overall": {"data": [1.0, 500, 1500, "Total"], "isController": false}, "titles": ["Apdex", "T (Toleration threshold)", "F (Frustration threshold)", "Label"], "items": [{"data": [1.0, 500, 1500, "Admin: Dashboard"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: My Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Get Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Place Order"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Search Products"], "isController": false}, {"data": [1.0, 500, 1500, "Admin: Get Orders"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: List Products"], "isController": false}, {"data": [1.0, 500, 1500, "Checkout"], "isController": true}, {"data": [1.0, 500, 1500, "Admin: Update Order Status"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Cart"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Product Details"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: Filter Products by Category"], "isController": false}, {"data": [1.0, 500, 1500, "Guest: List Categories"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Login"], "isController": false}, {"data": [1.0, 500, 1500, "Shopper: Add to Wishlist"], "isController": false}]}, function(index, item){
        switch(index){
            case 0:
                item = item.toFixed(3);
                break;
            case 1:
            case 2:
                item = formatDuration(item);
                break;
        }
        return item;
    }, [[0, 0]], 3);

    // Create statistics table
    createTable($("#statisticsTable"), {"supportsControllersDiscrimination": true, "overall": {"data": ["Total", 3846, 0, 0.0, 11.131045241809673, 3, 175, 9.0, 20.0, 24.649999999999636, 37.529999999999745, 21.376761248367288, 109.80343039595087, 9.56046627053053], "isController": false}, "titles": ["Label", "#Samples", "FAIL", "Error %", "Average", "Min", "Max", "Median", "90th pct", "95th pct", "99th pct", "Transactions/s", "Received", "Sent"], "items": [{"data": ["Admin: Dashboard", 257, 0, 0.0, 22.319066147859935, 10, 104, 19.0, 35.20000000000002, 39.0, 54.879999999999825, 1.4325210140242135, 3.2877905366519142, 1.2604506187849769], "isController": false}, {"data": ["Shopper: My Orders", 60, 0, 0.0, 5.216666666666666, 4, 19, 5.0, 7.0, 7.949999999999996, 19.0, 2.340276152586005, 9.40624177246665, 2.0637396150245726], "isController": false}, {"data": ["Admin: Login", 3, 0, 0.0, 115.0, 95, 133, 117.0, 133.0, 133.0, 133.0, 0.14903129657228018, 0.1583457526080477, 0.04424366616989568], "isController": false}, {"data": ["Shopper: Get Cart", 60, 0, 0.0, 4.5166666666666675, 3, 8, 4.0, 5.0, 6.0, 8.0, 2.3268440238889316, 1.639546410843093, 2.0496223726052896], "isController": false}, {"data": ["Guest: List Products", 502, 0, 0.0, 10.689243027888445, 4, 26, 8.0, 20.0, 21.0, 23.0, 2.870031044359703, 21.01808875299438, 0.563355703043262], "isController": false}, {"data": ["Shopper: Place Order", 60, 0, 0.0, 31.76666666666667, 21, 174, 29.0, 35.8, 38.89999999999999, 174.0, 2.3249505947998603, 2.298007807959081, 2.3113278374084554], "isController": false}, {"data": ["Guest: Search Products", 505, 0, 0.0, 11.437623762376237, 4, 43, 9.0, 21.0, 22.0, 24.0, 2.869106259196764, 1.5774369737604608, 0.5879082351161562], "isController": false}, {"data": ["Admin: Get Orders", 257, 0, 0.0, 11.66147859922179, 5, 34, 11.0, 15.0, 17.099999999999994, 29.67999999999995, 1.4332959672516967, 64.47111962653439, 1.2471354558801386], "isController": false}, {"data": ["Shopper: List Products", 180, 0, 0.0, 8.08333333333333, 4, 39, 6.0, 14.900000000000006, 22.94999999999999, 36.56999999999999, 6.927873142945116, 50.74554318855362, 6.203964523516281], "isController": false}, {"data": ["Checkout", 60, 0, 0.0, 31.76666666666667, 21, 174, 29.0, 35.8, 38.89999999999999, 174.0, 2.3248605083694978, 2.29791876549907, 2.31123827882827], "isController": true}, {"data": ["Admin: Update Order Status", 256, 0, 0.0, 10.968749999999996, 8, 175, 10.0, 12.300000000000011, 14.0, 24.010000000000048, 1.4465156489261315, 1.443210355371037, 1.333484541776615], "isController": false}, {"data": ["Shopper: Add to Cart", 180, 0, 0.0, 15.516666666666666, 10, 83, 14.0, 20.0, 26.94999999999999, 54.64999999999992, 6.930807439066651, 3.800287460051596, 6.481463098263448], "isController": false}, {"data": ["Guest: Product Details", 502, 0, 0.0, 6.609561752988052, 3, 20, 6.0, 11.0, 14.0, 17.0, 2.8701294988708157, 1.4583474779165833, 0.5370549369657814], "isController": false}, {"data": ["Guest: Filter Products by Category", 478, 0, 0.0, 8.8786610878661, 4, 34, 7.0, 15.0, 19.0, 22.20999999999998, 2.66224073785283, 4.478901098174305, 0.5406044797213001], "isController": false}, {"data": ["Guest: List Categories", 478, 0, 0.0, 8.06066945606694, 3, 78, 6.0, 15.0, 16.0, 23.41999999999996, 2.6620628202272223, 2.802445039262642, 0.49393743734684786], "isController": false}, {"data": ["Shopper: Login", 8, 0, 0.0, 112.375, 92, 140, 106.0, 140.0, 140.0, 140.0, 0.34113683851434906, 0.36937057588162553, 0.10160814037780905], "isController": false}, {"data": ["Shopper: Add to Wishlist", 60, 0, 0.0, 12.16666666666667, 7, 68, 11.0, 14.0, 16.0, 68.0, 2.3209933851688525, 2.3885001426443853, 2.1049113187110753], "isController": false}]}, function(index, item){
        switch(index){
            // Errors pct
            case 3:
                item = item.toFixed(2) + '%';
                break;
            // Mean
            case 4:
            // Mean
            case 7:
            // Median
            case 8:
            // Percentile 1
            case 9:
            // Percentile 2
            case 10:
            // Percentile 3
            case 11:
            // Throughput
            case 12:
            // Kbytes/s
            case 13:
            // Sent Kbytes/s
                item = item.toFixed(2);
                break;
        }
        return item;
    }, [[0, 0]], 0, summaryTableHeader);

    // Create error table
    createTable($("#errorsTable"), {"supportsControllersDiscrimination": false, "titles": ["Type of error", "Number of errors", "% in errors", "% in all samples"], "items": []}, function(index, item){
        switch(index){
            case 2:
            case 3:
                item = item.toFixed(2) + '%';
                break;
        }
        return item;
    }, [[1, 1]]);

        // Create top5 errors by sampler
    createTable($("#top5ErrorsBySamplerTable"), {"supportsControllersDiscrimination": false, "overall": {"data": ["Total", 3846, 0, "", "", "", "", "", "", "", "", "", ""], "isController": false}, "titles": ["Sample", "#Samples", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors", "Error", "#Errors"], "items": [{"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}, {"data": [], "isController": false}]}, function(index, item){
        return item;
    }, [[0, 0]], 0);

});
