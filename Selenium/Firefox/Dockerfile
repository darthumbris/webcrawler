FROM selenium/node-firefox:latest

USER root

RUN apt-get update \
	&& apt-get install --no-install-recommends -y \
	ca-certificates \
	libnss3-tools \
	&& rm -rf /var/lib/apt/lists/*

COPY Selenium/install-firefox-ca.sh /opt/bin/install-firefox-ca.sh

RUN chmod +x /opt/bin/install-firefox-ca.sh

ENTRYPOINT ["/opt/bin/install-firefox-ca.sh"]