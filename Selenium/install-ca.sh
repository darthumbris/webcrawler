#!/bin/bash
set -eu

CA_FILE=/shared-ca/mitmproxy-ca-cert.crt
SYSTEM_CA_FILE=/usr/local/share/ca-certificates/mitmproxy.crt

for i in {1..60}; do
    if [ -s "$CA_FILE" ]; then
        break
    fi

    sleep 1
done

if [ ! -s "$CA_FILE" ]; then
    echo "mitmproxy CA certificate was not found: $CA_FILE" >&2
    exit 1
fi

cp "$CA_FILE" "$SYSTEM_CA_FILE"
update-ca-certificates

NSS_DATABASE="sql:/home/seluser/.pki/nssdb"
NSS_CERTIFICATE="mitmproxy"

if command -v certutil >/dev/null 2>&1; then
    mkdir -p /home/seluser/.pki/nssdb
    chown -R seluser:seluser /home/seluser/.pki

    su -s /bin/bash seluser -c \
        "certutil -D -d '$NSS_DATABASE' -n '$NSS_CERTIFICATE' >/dev/null 2>&1 || true; \
         certutil -A -d '$NSS_DATABASE' -n '$NSS_CERTIFICATE' -t 'C,,' -i '$SYSTEM_CA_FILE'"
fi

exec /opt/bin/entry_point.sh