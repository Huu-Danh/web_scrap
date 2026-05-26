/*Code thêm*/

fetch('https://vapi.vnappmob.com/api/province/').then(response => response.json()).then(data => {
    let provinces = data.results;
    provinces.map(value => document.getElementById('provinces').innerHTML += `<option value='${value.province_id}'>${value.province_name}</option>`)
}).catch(error => {
    console.error('Loi goi api', error)
})

function fetchDistricts(provincesID) {
    fetch(`https://vapi.vnappmob.com/api/province/district/${provincesID}`).then(response => response.json()).then(data => {
        let district = data.results;
        district.map(value => document.getElementById('district').innerHTML += `<option value='${value.district_id}'>${value.district_name}</option>`)
    }).catch(error => {
        console.error('Loi goi api', error)
    })
}

function fetchWard(districtID) {
    fetch(`https://vapi.vnappmob.com/api/province/ward/${districtID}`).then(response => response.json()).then(data => {
        let Ward = data.results;
        Ward.map(value => document.getElementById('ward').innerHTML += `<option value='${value.ward_id}'>${value.ward_name}</option>`)
    }).catch(error => {
        console.error('Loi goi api', error)
    })
}

function getProvinces(event) {
    fetchDistricts(event.target.value);
}

function getDistricts(event) {
    fetchWard(event.target.value);
}